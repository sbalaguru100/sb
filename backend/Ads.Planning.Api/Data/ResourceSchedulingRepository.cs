using Ads.Planning.Api.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Globalization;

namespace Ads.Planning.Api.Data;

public class ResourceSchedulingRepository
{
    private readonly string _connectionString;
    private const string ViewName = "XXADS_PLAN_TOOL_SCHED_V";
    private const string TableName = "XXADS_PLAN_TOOL_SCHED";
    private const string AuditUser = "ADS_WEB";

    private const string ViewColumns = """
        TOOL_SCHED_ID, ROW_IDENTIFIER, START_DATE, END_DATE,
        RESOURCE_NAME, UOM, EQUIPMENT_SET, DAYS_REQUIRED,
        DAYS_AVAILABLE, DURATION, DEMAND_QUANTITY, SUPPLY_QUANTITY,
        UNMENT_DEMAND
        """;

    public ResourceSchedulingRepository(IConfiguration configuration)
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

    public async Task<IReadOnlyList<ResourceScheduleRow>> SearchAsync(
        ResourceScheduleSearchFilters filters,
        CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;

        var availableColumns = await GetViewColumnNamesAsync(connection, ct);

        var where = new List<string>();
        AddEqualsFilterIfColumnExists(availableColumns, where, cmd, "REGION", "region", filters.Region);
        AddEqualsFilterIfColumnExists(availableColumns, where, cmd, "DEPARTMENT_CLASS", "departmentClass", filters.DepartmentClass);
        AddEqualsFilterFirstAvailable(availableColumns, where, cmd, "resource", filters.Resource, "RESOURCE_NAME", "RESOURCE_CODE");
        AddEqualsFilterIfColumnExists(availableColumns, where, cmd, "ORG", "org", filters.Org);
        AddEqualsFilterIfColumnExists(availableColumns, where, cmd, "EQUIPMENT_SET", "equipmentSet", filters.EquipmentSet);

        var whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty;
        cmd.CommandText = $"SELECT {ViewColumns} FROM {ViewName}{whereSql} ORDER BY ROW_IDENTIFIER, START_DATE";

        var rows = new List<ResourceScheduleRow>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(MapRow(reader));
        }

        return rows;
    }

    public Task<IReadOnlyList<string>> GetRegionsAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT REGION FROM XXADS_PLAN_TOOL_REGIONS_V WHERE REGION IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetDepartmentClassesAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT DEPARTMENT_CLASS FROM XXADS_PLAN_TOOL_DEPT_CLASS_V WHERE DEPARTMENT_CLASS IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetResourcesAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT RESOURCE_CODE FROM XXADS_PLAN_TOOL_RESOURCE_V WHERE RESOURCE_CODE IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetOrgsAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT PLANT_ORG FROM XXADS_PLAN_TOOL_PLANTS_V WHERE PLANT_ORG IS NOT NULL ORDER BY 1", null, ct);

    public Task<IReadOnlyList<string>> GetEquipmentSetsAsync(CancellationToken ct) =>
        DistinctAsync("SELECT DISTINCT EQUIPMENT_SET FROM XXADS_PLAN_EQUIP_SET_EQ_V WHERE EQUIPMENT_SET IS NOT NULL ORDER BY 1", null, ct);

    public async Task<bool> UpdateDatesAsync(
        decimal toolSchedId,
        UpdateToolScheduleDatesInput input,
        CancellationToken ct)
    {
        await using var connection = await OpenAsync(ct);
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = $"""
            UPDATE {TableName}
            SET START_DATE = :startDate,
                END_DATE = :endDate,
                LAST_UPDATE_DATE = SYSDATE,
                LAST_UPDATED_BY = :auditUser
            WHERE TOOL_SCHED_ID = :toolSchedId
            """;

        cmd.Parameters.Add("startDate", (object?)input.StartDate ?? DBNull.Value);
        cmd.Parameters.Add("endDate", (object?)input.EndDate ?? DBNull.Value);
        cmd.Parameters.Add("auditUser", AuditUser);
        cmd.Parameters.Add("toolSchedId", toolSchedId);

        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    private async Task<IReadOnlyList<string>> DistinctAsync(
        string sql,
        (string name, string value)? bind,
        CancellationToken ct)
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

    private static void AddEqualsFilter(
        List<string> where,
        OracleCommand cmd,
        string column,
        string bind,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        where.Add($"{column} = :{bind}");
        cmd.Parameters.Add(bind, value.Trim());
    }

    private static void AddEqualsFilterIfColumnExists(
        HashSet<string> availableColumns,
        List<string> where,
        OracleCommand cmd,
        string column,
        string bind,
        string? value)
    {
        if (!availableColumns.Contains(column))
        {
            return;
        }

        AddEqualsFilter(where, cmd, column, bind, value);
    }

    private static void AddEqualsFilterFirstAvailable(
        HashSet<string> availableColumns,
        List<string> where,
        OracleCommand cmd,
        string bind,
        string? value,
        params string[] columns)
    {
        var column = columns.FirstOrDefault(availableColumns.Contains);
        if (string.IsNullOrWhiteSpace(column))
        {
            return;
        }

        AddEqualsFilter(where, cmd, column, bind, value);
    }

    private async Task<HashSet<string>> GetViewColumnNamesAsync(OracleConnection connection, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = """
            SELECT COLUMN_NAME
            FROM USER_TAB_COLUMNS
            WHERE TABLE_NAME = :viewName
            """;
        cmd.Parameters.Add("viewName", ViewName);

        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            if (!reader.IsDBNull(0))
            {
                columns.Add(reader.GetString(0));
            }
        }

        return columns;
    }

    private static ResourceScheduleRow MapRow(OracleDataReader r) => new()
    {
        ToolSchedId = r.GetDecimal(0),
        RowIdentifier = Str(r, 1),
        StartDate = Date(r, 2),
        EndDate = Date(r, 3),
        ResourceName = Str(r, 4),
        Uom = Str(r, 5),
        EquipmentSet = Str(r, 6),
        DaysRequired = Number(r, 7),
        DaysAvailable = Number(r, 8),
        Duration = Number(r, 9),
        DemandQuantity = Number(r, 10),
        SupplyQuantity = Number(r, 11),
        UnmentDemand = Number(r, 12),
    };

    private static string? Str(OracleDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static DateTime? Date(OracleDataReader r, int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);
    private static decimal? Number(OracleDataReader r, int i)
    {
        if (r.IsDBNull(i))
        {
            return null;
        }

        try
        {
            var oracleValue = r.GetOracleValue(i);
            if (oracleValue is OracleDecimal od)
            {
                var text = od.ToString();
                return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
                    ? parsed
                    : null;
            }

            var valueText = Convert.ToString(oracleValue, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(valueText))
            {
                return null;
            }

            return decimal.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out var fallback)
                ? fallback
                : null;
        }
        catch (OverflowException)
        {
            return null;
        }
        catch (InvalidCastException)
        {
            return null;
        }
    }
}
