using SiteBakim.Api.Dtos;

namespace SiteBakim.Api.Services;

public interface IMaintenanceService
{
    Task<PagedResult<MaintenanceResponseDto>> GetPagedAsync(
        int pageNumber, int pageSize, string? status, string? category, int? restrictToUserId);

    Task<MaintenanceDetailDto?> GetDetailByIdAsync(int id, int? restrictToUserId);
    Task<MaintenanceResponseDto> CreateAsync(CreateMaintenanceDto dto, int currentUserId);
    Task<bool> UpdateStatusAsync(int id, string newStatus);
    Task<NoteResponseDto?> AddNoteAsync(int requestId, string message, int senderUserId, int? restrictToUserId);
    Task<IReadOnlyList<NoteResponseDto>?> GetNotesAsync(int requestId, int? restrictToUserId);
}
