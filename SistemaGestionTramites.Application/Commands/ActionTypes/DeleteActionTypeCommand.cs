using MediatR;

namespace SistemaGestionTramites.Application.Commands.ActionTypes;

public record DeleteActionTypeCommand(Guid ActionTypeId) : IRequest<Unit>;

