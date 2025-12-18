using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.ActionTypes;

public record GetActionTypesQuery(bool? IsActive = null) : IRequest<List<ActionTypeDto>>;

