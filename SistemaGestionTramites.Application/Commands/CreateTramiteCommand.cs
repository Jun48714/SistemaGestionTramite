using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands;

public record CreateTramiteCommand(
    Guid TramiteTypeId,
    string Title,
    string? Description,
    byte Priority,
    Dictionary<string, object>? Fields,
    Guid ApplicantUserId
) : IRequest<TramiteResponse>;

