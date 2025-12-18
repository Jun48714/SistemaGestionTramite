using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record UpdateTramiteTypeCommand(
    Guid TramiteTypeId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    byte DefaultPriority,
    int? SlaHours,
    Guid? InitialAreaId
) : IRequest<TramiteTypeDto>;

