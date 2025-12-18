using MediatR;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record DeleteRequiredDocumentCommand(
    Guid TramiteTypeId,
    Guid RequiredDocId
) : IRequest<Unit>;

