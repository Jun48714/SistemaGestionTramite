using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.API.Hubs;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.API.Services;

public class TramiteNotificationService : ITramiteNotificationService
{
    private readonly IHubContext<TramitesHub> _hubContext;
    private readonly ILogger<TramiteNotificationService> _logger;

    public TramiteNotificationService(
        IHubContext<TramitesHub> hubContext,
        ILogger<TramiteNotificationService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyTramiteUpdatedAsync(
        Guid tramiteId,
        string ticketCode,
        byte statusId,
        Guid? currentAreaId,
        string? currentAreaName,
        string? actionCode,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var notification = new
            {
                tramiteId,
                ticketCode,
                status = statusId,
                currentAreaId,
                currentAreaName,
                performedAt = DateTime.UtcNow,
                actionCode
            };

            // Notificar al grupo del trámite
            await _hubContext.Clients
                .Group($"tramite:{tramiteId}")
                .SendAsync("TramiteUpdated", notification, cancellationToken);

            // Notificar al grupo del área si existe
            if (currentAreaId.HasValue)
            {
                await _hubContext.Clients
                    .Group($"area:{currentAreaId}")
                    .SendAsync("TramiteUpdated", notification, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar notificación SignalR para trámite {TramiteId}", tramiteId);
            // No lanzar excepción para no interrumpir el flujo principal
        }
    }
}

