using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record UpdateRequiredDocumentCommand(
    Guid TramiteTypeId,
    Guid RequiredDocId,
    bool IsRequired,
    int MinCount,
    int? MaxCount = null
) : IRequest<RequiredDocumentDto>;

