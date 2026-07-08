using System.Data;
using System.Data.Common;
using System.Text;
using Microsoft.Extensions.Configuration;
using MyPlanningWebAppl_30JUN.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace MyPlanningWebAppl_30JUN.Data;

public class EquipmentSetRepository : IEquipmentSetRepository
{
    private readonly string _connectionString;

    public EquipmentSetRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PlanningDb")
            ?? throw new InvalidOperationException("Connection string 'PlanningDb' is missing.");
    }

    public async Task<(IReadOnlyList<EquipmentSetDefinitionRow> Rows, int TotalCount)> SearchAsync(
        EquipmentSetSearchCriteria criteria,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var whereBuilder = new StringBuilder(" WHERE 1 = 1 ");
        var parameters = new List<OracleParameter>();

        AddFilter(whereBuilder, parameters, "PLANT", ":plant", criteria.Plant);
        AddFilter(whereBuilder, parameters, "EQUIPMENT_SET", ":equipmentSet", criteria.EquipmentSet);
        AddFilter(whereBuilder, parameters, "DEPARTMENT_CLASS", ":departmentClass", criteria.DepartmentClass);
        AddFilter(whereBuilder, parameters, "RESOURCE1", ":resource", criteria.Resource);
        AddFilter(whereBuilder, parameters, "EQUIPMENT", ":headEquipment", criteria.HeadEquipment);
        AddFilter(whereBuilder, parameters, "EQUIPMENT2", ":moldEquipment", criteria.MoldEquipment);
        AddFilter(whereBuilder, parameters, "EQUIPMENT_STATUS", ":equipmentStatus", criteria.EquipmentStatus);

        var whereClause = whereBuilder.ToString();

        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var totalCount = await GetTotalCountAsync(connection, whereClause, parameters, cancellationToken);

        var offset = (pageNumber - 1) * pageSize;
        var rows = new List<EquipmentSetDefinitionRow>();

        var dataSql = $@"
SELECT
    ID,
    PLANT,
    DEPARTMENT_CLASS,
    EQUIPMENT_STATUS,
    EQUIPMENT_SET,
    EQUIPMENT,
    EQUIPMENT2,
    OTHER1,
    OTHER2,
    OTHER3,
    OTHER4,
    NOTES,
    MAINTENANCE_ORG,
    MAINTENANCE_START_DATE,
    MAINTENANCE_END_DATE
FROM XXADS_PLAN_EQUIP_MASTER_V
{whereClause}
ORDER BY ID
OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY";

        await using (var cmd = new OracleCommand(dataSql, connection))
        {
            cmd.BindByName = true;
            foreach (var parameter in parameters)
            {
                cmd.Parameters.Add(CloneParameter(parameter));
            }

            cmd.Parameters.Add(new OracleParameter("offset", OracleDbType.Int32, offset, ParameterDirection.Input));
            cmd.Parameters.Add(new OracleParameter("pageSize", OracleDbType.Int32, pageSize, ParameterDirection.Input));

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new EquipmentSetDefinitionRow
                {
                    Id = ReadInt64(reader, "ID"),
                    Plant = ReadString(reader, "PLANT"),
                    DepartmentClass = ReadString(reader, "DEPARTMENT_CLASS"),
                    EquipmentStatus = ReadString(reader, "EQUIPMENT_STATUS"),
                    EquipmentSet = ReadString(reader, "EQUIPMENT_SET"),
                    Equipment = ReadString(reader, "EQUIPMENT"),
                    Equipment2 = ReadString(reader, "EQUIPMENT2"),
                    Other1 = ReadString(reader, "OTHER1"),
                    Other2 = ReadString(reader, "OTHER2"),
                    Other3 = ReadString(reader, "OTHER3"),
                    Other4 = ReadString(reader, "OTHER4"),
                    Notes = ReadString(reader, "NOTES"),
                    MaintenanceOrg = ReadString(reader, "MAINTENANCE_ORG"),
                    MaintenanceStartDate = ReadDateTime(reader, "MAINTENANCE_START_DATE"),
                    MaintenanceEndDate = ReadDateTime(reader, "MAINTENANCE_END_DATE")
                });
            }
        }

        return (rows, totalCount);
    }

    public async Task<EquipmentMasterInputModel?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var sqlCandidates = new[]
        {
            "SELECT * FROM XXADS_PLAN_EQUIP_MASTER_V WHERE ID = :id",
            "SELECT * FROM XXADS_PLAN_EQUIP_MASTER WHERE ID = :id"
        };

        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        Exception? lastException = null;
        EquipmentMasterInputModel? bestModel = null;
        var bestScore = -1;

        foreach (var sql in sqlCandidates)
        {
            try
            {
                await using var cmd = new OracleCommand(sql, connection);
                cmd.BindByName = true;
                cmd.Parameters.Add(new OracleParameter("id", OracleDbType.Int64, id, ParameterDirection.Input));

                await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
                if (!await reader.ReadAsync(cancellationToken))
                {
                    continue;
                }

                var candidate = new EquipmentMasterInputModel
                {
                    Id = ReadInt64Any(reader, "ID"),
                    EquipmentSet = ReadStringAny(reader, "EQUIPMENT_SET") ?? string.Empty,
                    EquipmentStatus = ReadStringAny(reader, "EQUIPMENT_STATUS"),
                    Equipment = ReadStringAny(reader, "EQUIPMENT"),
                    Equipment2 = ReadStringAny(reader, "EQUIPMENT2"),
                    Other1 = ReadStringAny(reader, "OTHER1", "OTHER_1"),
                    Other2 = ReadStringAny(reader, "OTHER2", "OTHER_2"),
                    Other3 = ReadStringAny(reader, "OTHER3", "OTHER_3"),
                    Other4 = ReadStringAny(reader, "OTHER4", "OTHER_4"),
                    Notes = ReadStringAny(reader, "NOTES"),
                    MaintenanceOrg = ReadStringAny(reader, "MAINTENANCE_ORG", "MAINTENANCEORG", "MAINT_ORG"),
                    MaintenanceStartDate = ReadDateTimeAny(reader, "MAINTENANCE_START_DATE", "MAINT_START_DATE"),
                    MaintenanceEndDate = ReadDateTimeAny(reader, "MAINTENANCE_END_DATE", "MAINT_END_DATE")
                };

                var score = 0;
                if (!string.IsNullOrWhiteSpace(candidate.Other1)) score++;
                if (!string.IsNullOrWhiteSpace(candidate.Other2)) score++;
                if (!string.IsNullOrWhiteSpace(candidate.Other3)) score++;
                if (!string.IsNullOrWhiteSpace(candidate.Other4)) score++;
                if (!string.IsNullOrWhiteSpace(candidate.Notes)) score++;
                if (!string.IsNullOrWhiteSpace(candidate.MaintenanceOrg)) score++;
                if (candidate.MaintenanceStartDate.HasValue) score++;
                if (candidate.MaintenanceEndDate.HasValue) score++;

                if (score > bestScore)
                {
                    bestModel = candidate;
                    bestScore = score;
                }

                if (bestScore == 8)
                {
                    break;
                }
            }
            catch (OracleException ex)
            {
                lastException = ex;
            }
        }

        if (bestModel is not null)
        {
            return bestModel;
        }

        if (lastException is not null)
        {
            throw lastException;
        }

        return null;
    }

    public async Task<long> CreateAsync(EquipmentMasterInputModel input, CancellationToken cancellationToken = default)
    {
        const string sql = @"
INSERT INTO XXADS_PLAN_EQUIP_MASTER
(
    ID,
    EQUIPMENT_SET,
    EQUIPMENT_STATUS,
    EQUIPMENT,
    EQUIPMENT2,
    OTHER1,
    OTHER2,
    OTHER3,
    OTHER4,
    NOTES,
    MAINTENANCE_ORG,
    MAINTENANCE_START_DATE,
    MAINTENANCE_END_DATE
)
VALUES
(
    XXADS_PLAN_EQUIP_MASTER_S.NEXTVAL,
    :equipmentSet,
    :equipmentStatus,
    :equipment,
    :equipment2,
    :other1,
    :other2,
    :other3,
    :other4,
    :notes,
    :maintenanceOrg,
    :maintenanceStartDate,
    :maintenanceEndDate
)
RETURNING ID INTO :newId";

        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var cmd = new OracleCommand(sql, connection);
        cmd.BindByName = true;

        AddCreateUpdateParameters(cmd, input);

        var newIdParam = new OracleParameter("newId", OracleDbType.Int64, ParameterDirection.Output);
        cmd.Parameters.Add(newIdParam);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return ToInt64(newIdParam.Value);
    }

    public async Task<bool> UpdateAsync(EquipmentMasterInputModel input, CancellationToken cancellationToken = default)
    {
        if (!input.Id.HasValue)
        {
            return false;
        }

        const string sql = @"
UPDATE XXADS_PLAN_EQUIP_MASTER
SET
    EQUIPMENT_SET = :equipmentSet,
    EQUIPMENT_STATUS = :equipmentStatus,
    EQUIPMENT = :equipment,
    EQUIPMENT2 = :equipment2,
    OTHER1 = :other1,
    OTHER2 = :other2,
    OTHER3 = :other3,
    OTHER4 = :other4,
    NOTES = :notes,
    MAINTENANCE_ORG = :maintenanceOrg,
    MAINTENANCE_START_DATE = :maintenanceStartDate,
    MAINTENANCE_END_DATE = :maintenanceEndDate
WHERE ID = :id";

        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var cmd = new OracleCommand(sql, connection);
        cmd.BindByName = true;

        AddCreateUpdateParameters(cmd, input);
        cmd.Parameters.Add(new OracleParameter("id", OracleDbType.Int64, input.Id.Value, ParameterDirection.Input));

        var rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<IReadOnlyList<string>> GetPlantLovAsync(CancellationToken cancellationToken = default)
    {
        return await GetDistinctValuesWithFallbackAsync(
            new[]
            {
                "SELECT DISTINCT PLANT FROM XXADS_PLAN_TOOL_PLANTS_V WHERE PLANT IS NOT NULL ORDER BY PLANT",
                "SELECT DISTINCT PLANT_ORG FROM XXADS_PLAN_TOOL_PLANTS_V WHERE PLANT_ORG IS NOT NULL ORDER BY PLANT_ORG"
            },
            cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetDepartmentClassLovAsync(string? plant, CancellationToken cancellationToken = default)
    {
        const string allSql = @"
SELECT DISTINCT DEPARTMENT_CLASS
FROM XXADS_PLAN_TOOL_DEPT_CLASS_V
WHERE DEPARTMENT_CLASS IS NOT NULL
ORDER BY DEPARTMENT_CLASS";

        const string byPlantSql = @"
SELECT DISTINCT DEPARTMENT_CLASS
FROM XXADS_PLAN_TOOL_DEPT_CLASS_V
WHERE DEPARTMENT_CLASS IS NOT NULL
  AND PLANT_ORG = :plant
ORDER BY DEPARTMENT_CLASS";

        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var cmd = new OracleCommand(string.IsNullOrWhiteSpace(plant) ? allSql : byPlantSql, connection);
        cmd.BindByName = true;
        if (!string.IsNullOrWhiteSpace(plant))
        {
            cmd.Parameters.Add(new OracleParameter("plant", OracleDbType.Varchar2, plant.Trim(), ParameterDirection.Input));
        }

        return await ExecuteDistinctLovCommandAsync(cmd, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetResourceLovAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
SELECT DISTINCT RESOURCE1
FROM XXADS_PLAN_EQUIP_SET_RES_V
WHERE RESOURCE1 IS NOT NULL
ORDER BY RESOURCE1";
        return await GetDistinctValuesAsync(sql, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetEquipmentSetLovAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
SELECT DISTINCT EQUIPMENT_SET
FROM XXADS_PLAN_EQUIP_SET_EQ_V
WHERE EQUIPMENT_SET IS NOT NULL
ORDER BY EQUIPMENT_SET";
        return await GetDistinctValuesAsync(sql, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetHeadEquipmentLovAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
SELECT DISTINCT ITEM
FROM XXADS_PLAN_HEAD_EQ_V
WHERE ITEM IS NOT NULL
ORDER BY ITEM";
        return await GetDistinctValuesAsync(sql, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetMoldEquipmentLovAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
SELECT DISTINCT ITEM
FROM XXADS_PLAN_MOLD_EQ_V
WHERE ITEM IS NOT NULL
ORDER BY ITEM";
        return await GetDistinctValuesAsync(sql, cancellationToken);
    }

    private static async Task<int> GetTotalCountAsync(
        OracleConnection connection,
        string whereClause,
        IEnumerable<OracleParameter> parameters,
        CancellationToken cancellationToken)
    {
        var countSql = $"SELECT COUNT(1) FROM XXADS_PLAN_EQUIP_MASTER_V {whereClause}";

        await using var countCmd = new OracleCommand(countSql, connection);
        countCmd.BindByName = true;
        foreach (var parameter in parameters)
        {
            countCmd.Parameters.Add(CloneParameter(parameter));
        }

        var result = await countCmd.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(ToInt64(result));
    }

    private async Task<IReadOnlyList<string>> GetDistinctValuesAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var cmd = new OracleCommand(sql, connection)
        {
            BindByName = true
        };

        return await ExecuteDistinctLovCommandAsync(cmd, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> GetDistinctValuesWithFallbackAsync(
        IEnumerable<string> sqlCandidates,
        CancellationToken cancellationToken)
    {
        Exception? lastException = null;

        foreach (var sql in sqlCandidates)
        {
            try
            {
                return await GetDistinctValuesAsync(sql, cancellationToken);
            }
            catch (OracleException ex)
            {
                lastException = ex;
            }
        }

        if (lastException is not null)
        {
            throw lastException;
        }

        return Array.Empty<string>();
    }

    private static async Task<IReadOnlyList<string>> ExecuteDistinctLovCommandAsync(
        OracleCommand cmd,
        CancellationToken cancellationToken)
    {
        var values = new List<string>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            if (reader.IsDBNull(0))
            {
                continue;
            }

            var value = reader.GetValue(0)?.ToString();
            if (!string.IsNullOrWhiteSpace(value))
            {
                values.Add(value.Trim());
            }
        }

        return values;
    }

    private static void AddFilter(
        StringBuilder whereBuilder,
        ICollection<OracleParameter> parameters,
        string columnName,
        string paramName,
        string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return;
        }

        var value = rawValue.Trim();
        whereBuilder.Append($" AND UPPER({columnName}) LIKE UPPER({paramName}) ");
        parameters.Add(new OracleParameter(paramName.TrimStart(':'), OracleDbType.Varchar2, $"%{value}%", ParameterDirection.Input));
    }

    private static void AddCreateUpdateParameters(OracleCommand cmd, EquipmentMasterInputModel input)
    {
        cmd.Parameters.Add(new OracleParameter("equipmentSet", OracleDbType.Varchar2, (object)input.EquipmentSet ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("equipmentStatus", OracleDbType.Varchar2, (object?)input.EquipmentStatus ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("equipment", OracleDbType.Varchar2, (object?)input.Equipment ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("equipment2", OracleDbType.Varchar2, (object?)input.Equipment2 ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("other1", OracleDbType.Varchar2, (object?)input.Other1 ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("other2", OracleDbType.Varchar2, (object?)input.Other2 ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("other3", OracleDbType.Varchar2, (object?)input.Other3 ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("other4", OracleDbType.Varchar2, (object?)input.Other4 ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("notes", OracleDbType.Varchar2, (object?)input.Notes ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("maintenanceOrg", OracleDbType.Varchar2, (object?)input.MaintenanceOrg ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("maintenanceStartDate", OracleDbType.Date, (object?)input.MaintenanceStartDate ?? DBNull.Value, ParameterDirection.Input));
        cmd.Parameters.Add(new OracleParameter("maintenanceEndDate", OracleDbType.Date, (object?)input.MaintenanceEndDate ?? DBNull.Value, ParameterDirection.Input));
    }

    private static OracleParameter CloneParameter(OracleParameter parameter)
        => new(parameter.ParameterName, parameter.OracleDbType, parameter.Value, parameter.Direction);

    private static string? ReadString(DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        if (value is OracleClob oracleClob)
        {
            return oracleClob.IsNull ? null : oracleClob.Value;
        }

        return value?.ToString();
    }

    private static string? ReadStringAny(DbDataReader reader, params string[] columns)
    {
        foreach (var column in columns)
        {
            if (TryGetOrdinal(reader, column, out var ordinal))
            {
                if (reader.IsDBNull(ordinal))
                {
                    return null;
                }

                var value = reader.GetValue(ordinal);
                if (value is OracleClob oracleClob)
                {
                    return oracleClob.IsNull ? null : oracleClob.Value;
                }

                return value?.ToString();
            }
        }

        return null;
    }

    private static long ReadInt64(DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0L : ToInt64(reader.GetValue(ordinal));
    }

    private static long ToInt64(object? value)
    {
        if (value is null || value == DBNull.Value)
        {
            return 0L;
        }

        if (value is OracleDecimal oracleDecimal)
        {
            return oracleDecimal.ToInt64();
        }

        return Convert.ToInt64(value);
    }

    private static DateTime? ReadDateTime(DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        if (value is DateTime dateTime)
        {
            return dateTime;
        }

        if (value is OracleDate oracleDate)
        {
            return oracleDate.IsNull ? null : oracleDate.Value;
        }

        if (value is OracleTimeStamp oracleTimestamp)
        {
            return oracleTimestamp.IsNull ? null : oracleTimestamp.Value;
        }

        return Convert.ToDateTime(value);
    }

    private static DateTime? ReadDateTimeAny(DbDataReader reader, params string[] columns)
    {
        foreach (var column in columns)
        {
            if (TryGetOrdinal(reader, column, out var ordinal))
            {
                if (reader.IsDBNull(ordinal))
                {
                    return null;
                }

                var value = reader.GetValue(ordinal);
                if (value is DateTime dateTime)
                {
                    return dateTime;
                }

                if (value is OracleDate oracleDate)
                {
                    return oracleDate.IsNull ? null : oracleDate.Value;
                }

                if (value is OracleTimeStamp oracleTimestamp)
                {
                    return oracleTimestamp.IsNull ? null : oracleTimestamp.Value;
                }

                return Convert.ToDateTime(value);
            }
        }

        return null;
    }

    private static long ReadInt64Any(DbDataReader reader, params string[] columns)
    {
        foreach (var column in columns)
        {
            if (TryGetOrdinal(reader, column, out var ordinal))
            {
                return reader.IsDBNull(ordinal) ? 0L : ToInt64(reader.GetValue(ordinal));
            }
        }

        return 0L;
    }

    private static bool TryGetOrdinal(DbDataReader reader, string column, out int ordinal)
    {
        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (string.Equals(reader.GetName(i), column, StringComparison.OrdinalIgnoreCase))
            {
                ordinal = i;
                return true;
            }
        }

        ordinal = -1;
        return false;
    }
}
