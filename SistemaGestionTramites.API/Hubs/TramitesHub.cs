using Microsoft.AspNetCore.SignalR;

namespace SistemaGestionTramites.API.Hubs;

public class TramitesHub : Hub
{
    public async Task JoinTramiteGroup(string tramiteId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"tramite:{tramiteId}");
    }

    public async Task LeaveTramiteGroup(string tramiteId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"tramite:{tramiteId}");
    }

    public async Task JoinAreaGroup(string areaId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"area:{areaId}");
    }

    public async Task LeaveAreaGroup(string areaId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"area:{areaId}");
    }
}

