using Ads.Planning.Api.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace Ads.Planning.Api.Data;

/// <summary>
/// Data access for the "Create New Equipment Set" feature. Reads from views
/// XXADS_PLAN_EQ_DEPT_RES_V / XXADS_PLAN_EQ_RES_V and writes to table XXADS_PLAN_EQUIP_SET.
/// </summary>
public class EquipmentSetRepository
{
    private readonly string _connectionString;

    private const string Table = "XXADS_PLAN_EQUIP_SET";
    private const string Sequence = "XXADS_PLAN_EQUIP_SET_S";
    private const string AuditUser = "ADS_WEB";
    private const string ResourcePlaceholder = "NONE";

    public EquipmentSetRepository(IConfiguration configuration)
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

    // ---- Reads --------------------------------------------------------------------------------

    public async Task<IReadOnlyList<EquipmentSetDeptResRow>> GetDeptResAsync(
        string? equipmentSet, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;

        var where = string.Empty;
        if (!string.IsNullOrWhiteSpace(equipmentSet))
        {
            where = " WHERE EQUIPMENT_SET = :equipmentSet";
            cmd.Parameters.Add("equipmentSet", equipmentSet.Trim());
        }

        cmd.CommandText = $"""
            SELECT EQUIPMENT_SET, DEPARTMENT_CLASS, RESOURCE_CODE
            FROM XXADS_PLAN_EQ_DEPT_RES_V{where}
            ORDER BY EQUIPMENT_SET, DEPARTMENT_CLASS, RESOURCE_CODE
            """;

        var rows = new List<EquipmentSetDeptResRow>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new EquipmentSetDeptResRow
            {
                EquipmentSet = Str(reader, 0),
                DepartmentClass = Str(reader, 1),
                ResourceCode = Str(reader, 2),
            });
        }

        return rows;
    }

    public Task<IReadOnlyList<string>> GetEquipmentSetLovAsync(CancellationToken ct) =>
        DistinctAsync(
            "SELECT DISTINCT EQUIPMENT_SET FROM XXADS_PLAN_EQ_DEPT_RES_V WHERE EQUIPMENT_SET IS NOT NULL ORDER BY 1",
            null, ct);

    public Task<IReadOnlyList<string>> GetResourceLovAsync(string equipmentSet, CancellationToken ct) =>
        DistinctAsync(
            "SELECT DISTINCT RESOURCE_CODE FROM XXADS_PLAN_EQ_RES_V WHERE EQUIPMENT_SET = :equipmentSet AND RESOURCE_CODE IS NOT NULL ORDER BY 1",
            ("equipmentSet", equipmentSet), ct);

    public async Task<IReadOnlyList<EquipmentSetResource>> GetResourcesAsync(
        string equipmentSet, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            SELECT ES_ID, EQUIPMENT_SET, RESOURCE1
            FROM {Table}
            WHERE EQUIPMENT_SET = :equipmentSet
            ORDER BY RESOURCE1
            """;
        cmd.Parameters.Add("equipmentSet", equipmentSet);

        var rows = new List<EquipmentSetResource>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new EquipmentSetResource
            {
                EsId = reader.GetDecimal(0),
                EquipmentSet = Str(reader, 1),
                Resource1 = Str(reader, 2),
            });
        }

        return rows;
    }

    // ---- Writes -------------------------------------------------------------------------------

    public Task<decimal> AddResourceAsync(AddResourceInput input, CancellationToken ct) =>
        InsertAsync(input.EquipmentSet, input.Resource1, ct);

    public Task<decimal> CreateEquipmentSetAsync(CreateEquipmentSetInput input, CancellationToken ct) =>
        InsertAsync(input.EquipmentSet, ResourcePlaceholder, ct);

    private async Task<decimal> InsertAsync(string equipmentSet, string resource1, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            INSERT INTO {Table} (
                ES_ID, EQUIPMENT_SET, RESOURCE1,
                CREATION_DATE, LAST_UPDATE_DATE, CREATED_BY, LAST_UPDATED_BY)
            VALUES (
                {Sequence}.NEXTVAL, :equipmentSet, :resource1,
                SYSDATE, SYSDATE, :auditUser, :auditUser)
            RETURNING ES_ID INTO :newEsId
            """;
        cmd.Parameters.Add("equipmentSet", equipmentSet);
        cmd.Parameters.Add("resource1", resource1);
        cmd.Parameters.Add("auditUser", AuditUser);
        var esIdParam = new OracleParameter("newEsId", OracleDbType.Decimal)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        cmd.Parameters.Add(esIdParam);

        await cmd.ExecuteNonQueryAsync(ct);
        return ((OracleDecimal)esIdParam.Value!).Value;
    }

    public async Task<bool> UpdateResourceAsync(decimal esId, UpdateResourceInput input, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            UPDATE {Table}
            SET RESOURCE1 = :resource1, LAST_UPDATE_DATE = SYSDATE, LAST_UPDATED_BY = :auditUser
            WHERE ES_ID = :esId
            """;
        cmd.Parameters.Add("resource1", input.Resource1);
        cmd.Parameters.Add("auditUser", AuditUser);
        cmd.Parameters.Add("esId", esId);

        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> DeleteResourceAsync(decimal esId, CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"DELETE FROM {Table} WHERE ES_ID = :esId";
        cmd.Parameters.Add("esId", esId);

        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    // ---- Helpers ------------------------------------------------------------------------------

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

    private static string? Str(OracleDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
}
