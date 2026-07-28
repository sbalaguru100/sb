using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

namespace Ads.Planning.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public HealthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>Liveness probe — does not touch the database.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", service = "ADS Planning API" });

    /// <summary>Readiness probe — verifies Oracle connectivity with SELECT 1 FROM dual.</summary>
    [HttpGet("db")]
    public async Task<IActionResult> GetDb(CancellationToken cancellationToken)
    {
        var connectionString = _configuration.GetConnectionString("OracleDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return StatusCode(500, new { status = "error", message = "OracleDb connection string is not configured." });
        }

        try
        {
            await using var connection = new OracleConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1 FROM dual";
            var result = await command.ExecuteScalarAsync(cancellationToken);

            return Ok(new { status = "ok", database = "oracle", result });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { status = "error", database = "oracle", message = ex.Message });
        }
    }
}
