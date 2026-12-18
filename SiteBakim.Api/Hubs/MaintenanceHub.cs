using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SiteBakim.Api.Services;

namespace SiteBakim.Api.Hubs;

[Authorize]
public class MaintenanceHub : Hub
{
    private readonly IMaintenanceService _maintenanceService;

    public MaintenanceHub(IMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    public override async Task OnConnectedAsync()
    {
        if (Context.User!.IsInRole("MANAGER"))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "managers");
        }

        await base.OnConnectedAsync();
    }

    public async Task JoinRequestGroup(int requestId)
    {
        int userId = int.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);
        int? restriction = Context.User!.IsInRole("RESIDENT") ? userId : null;

        var request = await _maintenanceService.GetDetailByIdAsync(requestId, restriction);
        if (request == null)
        {
            throw new HubException("Bu arıza kaydının canlı odasına katılma yetkiniz yok.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, $"request-{requestId}");
    }

    public async Task LeaveRequestGroup(int requestId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"request-{requestId}");
    }
}
