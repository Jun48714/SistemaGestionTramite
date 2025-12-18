using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.DocumentTypes;

public record UpdateDocumentTypeCommand(
    Guid DocumentTypeId,
    string Code,
    string Name,
    bool IsActive
) : IRequest<DocumentTypeDto>;

