namespace SistemaGestionTramites.Domain.Interfaces;

public interface ITramiteNotificationService
{
    Task NotifyTramiteUpdatedAsync(
        Guid tramiteId,
        string ticketCode,
        byte statusId,
        Guid? currentAreaId,
        string? currentAreaName,
        string? actionCode,
        CancellationToken cancellationToken = default);
}

