using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.ActionTypes;

public record CreateActionTypeCommand(
    string Code,
    string Name
) : IRequest<ActionTypeDto>;

