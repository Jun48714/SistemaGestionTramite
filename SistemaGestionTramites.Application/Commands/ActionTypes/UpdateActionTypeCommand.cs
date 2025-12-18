using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.ActionTypes;

public record UpdateActionTypeCommand(
    Guid ActionTypeId,
    string Code,
    string Name,
    bool IsActive
) : IRequest<ActionTypeDto>;

