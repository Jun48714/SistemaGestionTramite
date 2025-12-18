using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands;

public record PerformTramiteActionCommand(
    Guid TramiteId,
    string ActionCode,
    Guid PerformedByUserId,
    string? Notes = null,
    string? PublicNotes = null,
    Guid? ToAreaId = null,
    Guid? AssignedToUserId = null
) : IRequest<Unit>;

