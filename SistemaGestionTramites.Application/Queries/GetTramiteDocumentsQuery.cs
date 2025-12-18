using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetTramiteDocumentsQuery(Guid TramiteId) : IRequest<List<TramiteDocumentDto>>;

