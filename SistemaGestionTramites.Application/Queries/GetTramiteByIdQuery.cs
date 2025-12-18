using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetTramiteByIdQuery(Guid TramiteId) : IRequest<TramiteResponse?>;

