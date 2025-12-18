using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.DocumentTypes;

public record CreateDocumentTypeCommand(
    string Code,
    string Name
) : IRequest<DocumentTypeDto>;

