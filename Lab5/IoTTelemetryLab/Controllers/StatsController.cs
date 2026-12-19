using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
namespace IoTTelemetryLab.Controllers;
[ApiController]
[Route("api/stats")]
public class StatsController(ITelemetryRepository repo) : ControllerBase
{
    [HttpGet("pipes/low")]
    public async Task<ActionResult<List<PipeLowCount>>> Low(double below = 5, CancellationToken ct = default) =>
        await repo.GetLowCountsByPipeAsync(below, ct);
}
