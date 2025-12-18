using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.ActionTypes;

public record GetActionTypeByIdQuery(Guid ActionTypeId) : IRequest<ActionTypeDto?>;

