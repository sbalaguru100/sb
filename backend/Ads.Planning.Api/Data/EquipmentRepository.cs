using Ads.Planning.Api.Models;
using Oracle.ManagedDataAccess.Client;

namespace Ads.Planning.Api.Data;

/// <summary>
/// Data access for the Equipment Set Definition feature. Reads from the view
/// XXADS_PLAN_EQUIP_MASTER_V and writes to the table XXADS_PLAN_EQUIP_MASTER.
/// All SQL is parameterized (named binds).
/// </summary>
public class EquipmentRepository
{
    private readonly string _connectionString;

    private const string ViewName = "XXADS_PLAN_EQUIP_MASTER_V";
    private const string TableName = "XXADS_PLAN_EQUIP_MASTER";
    private const string SequenceName = "XXADS_PLAN_EQUIP_MASTER_S";
    private const string AuditUser = "ADS_WEB";

    private const string ViewColumns = """
        EM_ID, PLANT, PRODUCT_LINE, DEPARTMENT_CLASS, RESOURCE1, EQUIPMENT,
        EQUIPMENT_SET, EQUIPMENT_STATUS, EXPECTED_RETURN_DATE, NOTES, EQUIPMENT2,
        OTHER1, OTHER2, OTHER3, OTHER4, MAINTENANCE_START_DATE, MAINTENANCE_END_DATE,
        MAINTENANCE_ORG
        """;

    public EquipmentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OracleDb")
            ?? throw new InvalidOperationException("OracleDb connection string is not configured.");
    }

    private async Task<OracleConnection> OpenAsync(CancellationToken ct)
    {
        var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }

    // Adds a case-insensitive CONTAINS filter (UPPER(col) LIKE %value%) when the value is non-empty.
    private static void AddContainsFilter(
        List<string> where, OracleCommand cmd, string column, string bind, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        where.Add($"UPPER({column}) LIKE '%' || UPPER(:{bind}) || '%'");
        cmd.Parameters.Add(bind, value.Trim());
    }

    public async Task<PagedResult<EquipmentSetRow>> SearchAsync(
        EquipmentSearchFilters filters, int page, int pageSize, CancellationToken ct)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 200 ? 15 : pageSize;

        await using var connection = await OpenAsync(ct);

        // Build the shared WHERE clause once, binding the same values into both commands.
        static List<string> BuildWhere(OracleCommand cmd, EquipmentSearchFilters f)
        {
            var w = new List<string>();
            AddContainsFilter(w, cmd, "PLANT", "plant", f.Plant);
            AddContainsFilter(w, cmd, "EQUIPMENT_SET", "equipmentSet", f.EquipmentSet);
            AddContainsFilter(w, cmd, "DEPARTMENT_CLASS", "departmentClass", f.DepartmentClass);
            AddContainsFilter(w, cmd, "RESOURCE1", "resource", f.Resource);
            AddContainsFilter(w, cmd, "EQUIPMENT", "headEquipment", f.HeadEquipment);
            AddContainsFilter(w, cmd, "EQUIPMENT2", "moldEquipment", f.MoldEquipment);
            AddContainsFilter(w, cmd, "EQUIPMENT_STATUS", "equipmentStatus", f.EquipmentStatus);
            return w;
        }

        // Total count
        int total;
        await using (var countCmd = connection.CreateCommand())
        {
            countCmd.BindByName = true;
            var where = BuildWhere(countCmd, filters);
            var whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty;
            countCmd.CommandText = $"SELECT COUNT(*) FROM {ViewName}{whereSql}";
            var scalar = await countCmd.ExecuteScalarAsync(ct);
            total = Convert.ToInt32(scalar);
        }

        // Page of rows
        var items = new List<EquipmentSetRow>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.BindByName = true;
            var where = BuildWhere(cmd, filters);
            var whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty;
            cmd.CommandText = $"""
                SELECT {ViewColumns} FROM {ViewName}{whereSql}
                ORDER BY EM_ID
                OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY
                """;
            cmd.Parameters.Add("offset", (page - 1) * pageSize);
            cmd.Parameters.Add("pageSize", pageSize);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapRow(reader));
            }
        }

        return new PagedResult<EquipmentSetRow>
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize,
        };
    }

    public async Task<EquipmentSetRow?> GetByIdAsync(decimal emId, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"SELECT {ViewColumns} FROM {ViewName} WHERE EM_ID = :emId";
        cmd.Parameters.Add("emId", emId);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapRow(reader) : null;
    }

    public async Task<decimal> CreateAsync(EquipmentMasterInput input, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            INSERT INTO {TableName} (
                EM_ID, EQUIPMENT_SET, EQUIPMENT_STATUS, EQUIPMENT, EQUIPMENT2,
                OTHER1, OTHER2, OTHER3, OTHER4, NOTES, MAINTENANCE_ORG,
                MAINTENANCE_START_DATE, MAINTENANCE_END_DATE,
                CREATION_DATE, LAST_UPDATE_DATE, CREATED_BY, LAST_UPDATED_BY)
            VALUES (
                {SequenceName}.NEXTVAL, :equipmentSet, :equipmentStatus, :equipment, :equipment2,
                :other1, :other2, :other3, :other4, :notes, :maintenanceOrg,
                :maintenanceStartDate, :maintenanceEndDate,
                SYSDATE, SYSDATE, :auditUser, :auditUser)
            RETURNING EM_ID INTO :newEmId
            """;

        BindInput(cmd, input);
        cmd.Parameters.Add("auditUser", AuditUser);
        var emIdParam = new OracleParameter("newEmId", OracleDbType.Decimal)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        cmd.Parameters.Add(emIdParam);

        await cmd.ExecuteNonQueryAsync(ct);

        var oracleDecimal = (Oracle.ManagedDataAccess.Types.OracleDecimal)emIdParam.Value!;
        return oracleDecimal.Value;
    }

    public async Task<bool> UpdateAsync(decimal emId, EquipmentMasterInput input, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            UPDATE {TableName} SET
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
                MAINTENANCE_END_DATE = :maintenanceEndDate,
                LAST_UPDATE_DATE = SYSDATE,
                LAST_UPDATED_BY = :auditUser
            WHERE EM_ID = :emId
            """;

        BindInput(cmd, input);
        cmd.Parameters.Add("auditUser", AuditUser);
        cmd.Parameters.Add("emId", emId);

        var affected = await cmd.ExecuteNonQueryAsync(ct);
        return affected > 0;
    }

    // ---- List-of-values helpers ---------------------------------------------------------------

    public Task<IReadOnlyList<string>> GetPlantsAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT PLANT_ORG FROM XXADS_PLAN_TOOL_PLANTS_V WHERE PLANT_ORG IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetDepartmentClassesAsync(string? plant, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(plant))
        {
            return DistinctAsync(
                "SELECT DISTINCT DEPARTMENT_CLASS FROM XXADS_PLAN_TOOL_DEPT_CLASS_V WHERE DEPARTMENT_CLASS IS NOT NULL ORDER BY 1",
                null, ct);
        }

        return DistinctAsync(
            "SELECT DISTINCT DEPARTMENT_CLASS FROM XXADS_PLAN_TOOL_DEPT_CLASS_V WHERE PLANT_ORG = :plant AND DEPARTMENT_CLASS IS NOT NULL ORDER BY 1",
            ("plant", plant.Trim()), ct);
    }

    public Task<IReadOnlyList<string>> GetResourcesAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT RESOURCE1 FROM XXADS_PLAN_EQUIP_SET_RES_V WHERE RESOURCE1 IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetEquipmentSetsAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT EQUIPMENT_SET FROM XXADS_PLAN_EQUIP_SET_EQ_V WHERE EQUIPMENT_SET IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetHeadEquipmentAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT ITEM FROM XXADS_PLAN_HEAD_EQ_V WHERE ITEM IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetMoldEquipmentAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT ITEM FROM XXADS_PLAN_MOLD_EQ_V WHERE ITEM IS NOT NULL ORDER BY 1", null, ct);

    private async Task<IReadOnlyList<string>> DistinctAsync(
        string sql, (string name, string value)? bind, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = sql;
        if (bind is { } b)
        {
            cmd.Parameters.Add(b.name, b.value);
        }

        var values = new List<string>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            if (!reader.IsDBNull(0))
            {
                values.Add(reader.GetString(0));
            }
        }

        return values;
    }

    // ---- Mapping helpers ----------------------------------------------------------------------

    private static void BindInput(OracleCommand cmd, EquipmentMasterInput input)
    {
        cmd.Parameters.Add("equipmentSet", (object?)input.EquipmentSet ?? DBNull.Value);
        cmd.Parameters.Add("equipmentStatus", (object?)input.EquipmentStatus ?? DBNull.Value);
        cmd.Parameters.Add("equipment", (object?)input.Equipment ?? DBNull.Value);
        cmd.Parameters.Add("equipment2", (object?)input.Equipment2 ?? DBNull.Value);
        cmd.Parameters.Add("other1", (object?)input.Other1 ?? DBNull.Value);
        cmd.Parameters.Add("other2", (object?)input.Other2 ?? DBNull.Value);
        cmd.Parameters.Add("other3", (object?)input.Other3 ?? DBNull.Value);
        cmd.Parameters.Add("other4", (object?)input.Other4 ?? DBNull.Value);
        cmd.Parameters.Add("notes", (object?)input.Notes ?? DBNull.Value);
        cmd.Parameters.Add("maintenanceOrg", (object?)input.MaintenanceOrg ?? DBNull.Value);
        cmd.Parameters.Add("maintenanceStartDate", (object?)input.MaintenanceStartDate ?? DBNull.Value);
        cmd.Parameters.Add("maintenanceEndDate", (object?)input.MaintenanceEndDate ?? DBNull.Value);
    }

    private static EquipmentSetRow MapRow(OracleDataReader r) => new()
    {
        EmId = r.GetDecimal(0),
        Plant = Str(r, 1),
        ProductLine = Str(r, 2),
        DepartmentClass = Str(r, 3),
        Resource1 = Str(r, 4),
        Equipment = Str(r, 5),
        EquipmentSet = Str(r, 6),
        EquipmentStatus = Str(r, 7),
        ExpectedReturnDate = Date(r, 8),
        Notes = Str(r, 9),
        Equipment2 = Str(r, 10),
        Other1 = Str(r, 11),
        Other2 = Str(r, 12),
        Other3 = Str(r, 13),
        Other4 = Str(r, 14),
        MaintenanceStartDate = Date(r, 15),
        MaintenanceEndDate = Date(r, 16),
        MaintenanceOrg = Str(r, 17),
    };

    private static string? Str(OracleDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static DateTime? Date(OracleDataReader r, int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);
}
