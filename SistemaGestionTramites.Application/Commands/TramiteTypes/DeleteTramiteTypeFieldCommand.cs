using MediatR;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record DeleteTramiteTypeFieldCommand(
    Guid TramiteTypeId,
    Guid FieldId
) : IRequest<Unit>;

