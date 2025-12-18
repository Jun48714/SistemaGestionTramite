using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record AddRequiredDocumentCommand(
    Guid TramiteTypeId,
    Guid DocumentTypeId,
    bool IsRequired,
    int MinCount,
    int? MaxCount = null
) : IRequest<RequiredDocumentDto>;

