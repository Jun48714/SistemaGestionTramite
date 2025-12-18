using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record UpdateTramiteTypeFieldCommand(
    Guid TramiteTypeId,
    Guid FieldId,
    string FieldKey,
    string Label,
    string DataType,
    bool IsRequired,
    int SortOrder,
    string? OptionsJson = null
) : IRequest<TramiteTypeFieldDto>;

