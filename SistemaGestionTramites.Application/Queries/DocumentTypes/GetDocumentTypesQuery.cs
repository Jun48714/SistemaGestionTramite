using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.DocumentTypes;

public record GetDocumentTypesQuery(bool? IsActive = null) : IRequest<List<DocumentTypeDto>>;

