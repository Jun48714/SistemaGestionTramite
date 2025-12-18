using MediatR;

namespace SistemaGestionTramites.Application.Commands.Areas;

public record DeleteAreaCommand(Guid AreaId) : IRequest<Unit>;

