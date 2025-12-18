using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Areas;

public record UpdateAreaCommand(
    Guid AreaId,
    string Code,
    string Name,
    string? Description,
    Guid? ParentAreaId,
    bool IsActive
) : IRequest<AreaDto>;

