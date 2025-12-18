using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Areas;

public record CreateAreaCommand(
    string Code,
    string Name,
    string? Description,
    Guid? ParentAreaId
) : IRequest<AreaDto>;

