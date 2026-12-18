using Microsoft.EntityFrameworkCore;
using SiteBakim.Api.Data;
using SiteBakim.Api.Dtos;
using SiteBakim.Api.Entities;

namespace SiteBakim.Api.Repositories;

public class EfMaintenanceRepository : EfGenericRepository<MaintenanceRequest>, IMaintenanceRepository
{
    public EfMaintenanceRepository(SiteBakimDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<MaintenanceRequest>> GetPagedAsync(
        int pageNumber, int pageSize, string? status, string? category, int? createdByUserId)
    {
        IQueryable<MaintenanceRequest> query = _dbSet
            .AsNoTracking()
            .Include(r => r.CreatedByUser);

        if (createdByUserId.HasValue)
            query = query.Where(r => r.CreatedByUserId == createdByUserId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status.ToLower() == status.ToLower());

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(r => r.Category.ToLower() == category.ToLower());

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<MaintenanceRequest>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<MaintenanceRequest?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(r => r.CreatedByUser)
            .Include(r => r.Notes.OrderBy(n => n.CreatedAt))
                .ThenInclude(n => n.SenderUser)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IReadOnlyList<MaintenanceNote>> GetNotesAsync(int requestId)
    {
        return await _context.MaintenanceNotes
            .AsNoTracking()
            .Include(n => n.SenderUser)
            .Where(n => n.MaintenanceRequestId == requestId)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<MaintenanceNote> AddNoteAsync(MaintenanceNote note)
    {
        await _context.MaintenanceNotes.AddAsync(note);
        await _context.SaveChangesAsync();
        await _context.Entry(note).Reference(n => n.SenderUser).LoadAsync();
        return note;
    }
}
