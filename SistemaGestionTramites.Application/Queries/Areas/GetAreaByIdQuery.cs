using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Areas;

public record GetAreaByIdQuery(Guid AreaId) : IRequest<AreaDto?>;

