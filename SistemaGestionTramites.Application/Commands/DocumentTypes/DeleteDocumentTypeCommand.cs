using MediatR;

namespace SistemaGestionTramites.Application.Commands.DocumentTypes;

public record DeleteDocumentTypeCommand(Guid DocumentTypeId) : IRequest<Unit>;

