using SiteBakim.Api.Dtos;
using SiteBakim.Api.Entities;

namespace SiteBakim.Api.Repositories;

public interface IMaintenanceRepository : IGenericRepository<MaintenanceRequest>
{
    Task<PagedResult<MaintenanceRequest>> GetPagedAsync(
        int pageNumber, int pageSize, string? status, string? category, int? createdByUserId);

    Task<MaintenanceRequest?> GetByIdWithDetailsAsync(int id);
    Task<IReadOnlyList<MaintenanceNote>> GetNotesAsync(int requestId);
    Task<MaintenanceNote> AddNoteAsync(MaintenanceNote note);
}
