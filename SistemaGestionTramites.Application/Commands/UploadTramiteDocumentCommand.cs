using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands;

public record UploadTramiteDocumentCommand(
    Guid TramiteId,
    Guid DocumentTypeId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string? Notes,
    Guid UploadedByUserId
) : IRequest<TramiteDocumentDto>;

