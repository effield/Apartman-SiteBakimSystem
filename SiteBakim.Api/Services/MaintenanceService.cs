using Microsoft.AspNetCore.SignalR;
using SiteBakim.Api.Dtos;
using SiteBakim.Api.Entities;
using SiteBakim.Api.Hubs;
using SiteBakim.Api.Middlewares;
using SiteBakim.Api.Repositories;

namespace SiteBakim.Api.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly IMaintenanceRepository _repository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IHubContext<MaintenanceHub> _hubContext;
    private readonly ILogger<MaintenanceService> _logger;

    private static readonly string[] ClosedStatuses = ["Cozuldu", "IptalEdildi"];

    public MaintenanceService(
        IMaintenanceRepository repository,
        IGenericRepository<User> userRepository,
        IHubContext<MaintenanceHub> hubContext,
        ILogger<MaintenanceService> logger)
    {
        _repository = repository;
        _userRepository = userRepository;
        _hubContext = hubContext;
        _logger = logger;
    }

    private static bool CanAccess(MaintenanceRequest req, int? restrictToUserId) =>
        restrictToUserId == null || req.CreatedByUserId == restrictToUserId;

    private static MaintenanceResponseDto ToDto(MaintenanceRequest r, string? fallbackName = null) => new()
    {
        Id = r.Id,
        Title = r.Title,
        Description = r.Description,
        BlockName = r.BlockName,
        ApartmentNo = r.ApartmentNo,
        AreaType = r.AreaType,
        Category = r.Category,
        Urgency = r.Urgency,
        Status = r.Status,
        CreatedByUserId = r.CreatedByUserId,
        CreatedByName = r.CreatedByUser?.FullName ?? fallbackName ?? "Bilinmeyen Kullanıcı",
        CreatedAt = r.CreatedAt
    };

    private static NoteResponseDto ToNoteDto(MaintenanceNote n, string? fallbackName = null) => new()
    {
        Id = n.Id,
        MaintenanceRequestId = n.MaintenanceRequestId,
        SenderUserId = n.SenderUserId,
        SenderName = n.SenderUser?.FullName ?? fallbackName ?? "Bilinmeyen Kullanıcı",
        Message = n.Message,
        CreatedAt = n.CreatedAt
    };

    public async Task<PagedResult<MaintenanceResponseDto>> GetPagedAsync(
        int pageNumber, int pageSize, string? status, string? category, int? restrictToUserId)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = Math.Clamp(pageSize, 1, 50);

        var page = await _repository.GetPagedAsync(pageNumber, pageSize, status, category, restrictToUserId);
        var items = page.Items.Select(r => ToDto(r)).ToList();

        return new PagedResult<MaintenanceResponseDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    public async Task<MaintenanceDetailDto?> GetDetailByIdAsync(int id, int? restrictToUserId)
    {
        var req = await _repository.GetByIdWithDetailsAsync(id);
        if (req == null || !CanAccess(req, restrictToUserId))
            return null;

        return new MaintenanceDetailDto
        {
            Id = req.Id,
            Title = req.Title,
            Description = req.Description,
            BlockName = req.BlockName,
            ApartmentNo = req.ApartmentNo,
            AreaType = req.AreaType,
            Category = req.Category,
            Urgency = req.Urgency,
            Status = req.Status,
            CreatedByUserId = req.CreatedByUserId,
            CreatedByName = req.CreatedByUser?.FullName ?? "Bilinmeyen Kullanıcı",
            CreatedAt = req.CreatedAt,
            Notes = req.Notes.Select(n => ToNoteDto(n)).ToList()
        };
    }

    public async Task<MaintenanceResponseDto> CreateAsync(CreateMaintenanceDto dto, int currentUserId)
    {
        var entity = new MaintenanceRequest
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            BlockName = dto.BlockName.Trim(),
            ApartmentNo = dto.AreaType == "OrtakAlan" ? 0 : dto.ApartmentNo,
            AreaType = dto.AreaType,
            Category = dto.Category,
            Urgency = dto.Urgency,
            Status = "Beklemede",
            CreatedByUserId = currentUserId
        };

        var saved = await _repository.AddAsync(entity);
        var creator = await _userRepository.GetByIdAsync(currentUserId);
        var response = ToDto(saved, creator?.FullName);

        _logger.LogInformation("Yeni arıza kaydı oluşturuldu: {RequestId} (Kullanıcı: {UserId})", saved.Id, currentUserId);

        // Yöneticilerin odasına anlık bildirim gönder
        await _hubContext.Clients.Group("managers").SendAsync("NewRequestCreated", response);

        return response;
    }

    public async Task<bool> UpdateStatusAsync(int id, string newStatus)
    {
        var req = await _repository.GetByIdAsync(id);
        if (req == null)
            return false;

        // ÖZGÜN İŞ KURALI 1: Kapanmış kaydın durumu sonradan değiştirilemez (400 BadRequest)
        if (ClosedStatuses.Contains(req.Status))
            throw new BusinessRuleException($"'{req.Status}' durumundaki kapanmış bir arıza kaydının durumu değiştirilemez.");

        req.Status = newStatus;
        await _repository.UpdateAsync(req);

        _logger.LogInformation("{RequestId} numaralı arıza durumu {Status} olarak güncellendi.", id, newStatus);

        await _hubContext.Clients.Group($"request-{id}")
            .SendAsync("StatusChanged", new { requestId = id, newStatus });

        return true;
    }

    public async Task<NoteResponseDto?> AddNoteAsync(int requestId, string message, int senderUserId, int? restrictToUserId)
    {
        var req = await _repository.GetByIdAsync(requestId);
        if (req == null || !CanAccess(req, restrictToUserId))
            return null;

        // ÖZGÜN İŞ KURALI 2: Kapanmış kayda yeni mesaj/not eklenemez (400 BadRequest)
        if (ClosedStatuses.Contains(req.Status))
            throw new BusinessRuleException($"'{req.Status}' durumundaki kapanmış bir arıza kaydına yeni mesaj eklenemez.");

        var savedNote = await _repository.AddNoteAsync(new MaintenanceNote
        {
            MaintenanceRequestId = requestId,
            SenderUserId = senderUserId,
            Message = message.Trim()
        });

        _logger.LogInformation("{RequestId} numaralı arızaya yeni mesaj eklendi (Gönderen: {UserId})", requestId, senderUserId);

        // Yönetici ilk kez yanıt veriyorsa ve kayıt hala Beklemede ise otomatik Inceleniyor olur
        bool isManager = restrictToUserId == null;
        if (isManager && req.Status == "Beklemede")
        {
            req.Status = "Inceleniyor";
            await _repository.UpdateAsync(req);

            await _hubContext.Clients.Group($"request-{requestId}")
                .SendAsync("StatusChanged", new { requestId, newStatus = req.Status });
        }

        var response = ToNoteDto(savedNote);

        await _hubContext.Clients.Group($"request-{requestId}")
            .SendAsync("ReceiveNote", response);

        return response;
    }

    public async Task<IReadOnlyList<NoteResponseDto>?> GetNotesAsync(int requestId, int? restrictToUserId)
    {
        var req = await _repository.GetByIdAsync(requestId);
        if (req == null || !CanAccess(req, restrictToUserId))
            return null;

        var notes = await _repository.GetNotesAsync(requestId);
        return notes.Select(n => ToNoteDto(n)).ToList();
    }
}
