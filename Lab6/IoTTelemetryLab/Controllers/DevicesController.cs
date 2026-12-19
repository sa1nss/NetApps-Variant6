using Microsoft.AspNetCore.Authorization;
using IoTTelemetryLab.Security;
using System.ComponentModel.DataAnnotations;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
namespace IoTTelemetryLab.Controllers;
[ApiController]
[Authorize]
[Route("api/devices")]
public class DevicesController(ITelemetryRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DeviceSummary>>> GetAll(CancellationToken ct) =>
        await repo.GetSummariesAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceSummary>> GetById(int id, CancellationToken ct)
    {
        var item = await repo.GetSummaryAsync(id, ct);
        if (item is null) return NotFound();
        return item;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeviceSummary>> Create(DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await repo.DeviceNameExistsAsync(name, ct: ct)) return Problem(statusCode: 409, detail: "Name already exists");
        var d = await repo.AddDeviceAsync(name, ct);
        return CreatedAtAction(nameof(GetById), new { id = d.Id }, new DeviceSummary(d.Id, d.Name, 0));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Rename(int id, DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (!await repo.DeviceExistsAsync(id, ct)) return NotFound();
        if (await repo.DeviceNameExistsAsync(name, id, ct)) return Problem(statusCode: 409, detail: "Name already exists");
        return await repo.RenameDeviceAsync(id, name, ct) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await repo.DeleteDeviceAsync(id, ct) ? NoContent() : NotFound();

    [HttpGet("pipe-minimum")]
    public async Task<ActionResult<List<DevicePipeMinimum>>> PipeMinimum(int pipe = 25, CancellationToken ct = default) =>
        await repo.GetMinimumByPipeAsync(pipe, ct);
}
