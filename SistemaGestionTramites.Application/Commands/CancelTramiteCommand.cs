using MediatR;

namespace SistemaGestionTramites.Application.Commands;

public record CancelTramiteCommand(
    Guid TramiteId,
    Guid CancelledByUserId,
    string? Reason = null
) : IRequest<Unit>;

