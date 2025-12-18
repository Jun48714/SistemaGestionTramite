using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record CreateTramiteTypeCommand(
    Guid CategoryId,
    Guid? InitialAreaId,
    string Code,
    string Name,
    string? Description,
    byte DefaultPriority,
    int? SlaHours
) : IRequest<TramiteTypeDto>;

