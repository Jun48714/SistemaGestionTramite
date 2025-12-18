using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.TramiteTypes;

public record GetTramiteTypesQuery(bool? IsActive = null) : IRequest<List<TramiteTypeDto>>;

