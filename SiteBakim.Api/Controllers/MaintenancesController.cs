using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiteBakim.Api.Dtos;
using SiteBakim.Api.Services;

namespace SiteBakim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaintenancesController : ControllerBase
{
    private readonly IMaintenanceService _service;
    private readonly ILogger<MaintenancesController> _logger;

    public MaintenancesController(IMaintenanceService service, ILogger<MaintenancesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private int? GetAccessRestriction() =>
        User.IsInRole("RESIDENT") ? GetCurrentUserId() : null;

    private NotFoundObjectResult RequestNotFound(int id) =>
        NotFound(new { message = $"{id} numaralı arıza kaydı bulunamadı." });

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null,
        [FromQuery] string? category = null)
    {
        var result = await _service.GetPagedAsync(pageNumber, pageSize, status, category, GetAccessRestriction());
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var detail = await _service.GetDetailByIdAsync(id, GetAccessRestriction());
        if (detail == null)
        {
            _logger.LogWarning("{RequestId} numaralı arıza kaydı bulunamadı veya erişim yetkisi yok.", id);
            return RequestNotFound(id);
        }

        return Ok(detail);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMaintenanceDto dto)
    {
        var created = await _service.CreateAsync(dto, GetCurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateMaintenanceStatusDto dto)
    {
        var updated = await _service.UpdateStatusAsync(id, dto.Status);
        if (!updated)
            return RequestNotFound(id);

        return Ok(new { message = $"Arıza durumu '{dto.Status}' olarak güncellendi." });
    }

    [HttpGet("{id:int}/notes")]
    public async Task<IActionResult> GetNotes(int id)
    {
        var notes = await _service.GetNotesAsync(id, GetAccessRestriction());
        return notes == null ? RequestNotFound(id) : Ok(notes);
    }

    [HttpPost("{id:int}/notes")]
    public async Task<IActionResult> AddNote(int id, [FromBody] CreateNoteDto dto)
    {
        var note = await _service.AddNoteAsync(id, dto.Message, GetCurrentUserId(), GetAccessRestriction());
        return note == null ? RequestNotFound(id) : StatusCode(201, note);
    }

    // Sunumda GlobalExceptionMiddleware'in 500 ProblemDetails döndüğünü göstermek için test ucu
    [HttpGet("error-test")]
    [AllowAnonymous]
    public IActionResult ErrorTest()
    {
        throw new InvalidOperationException("Simüle edilmiş sunucu hatası!");
    }
}
