using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Areas;

public record GetAreasQuery(bool? IsActive = null) : IRequest<List<AreaDto>>;

