using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.DocumentTypes;

public record GetDocumentTypeByIdQuery(Guid DocumentTypeId) : IRequest<DocumentTypeDto?>;

