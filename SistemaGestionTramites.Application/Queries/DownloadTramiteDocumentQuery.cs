using MediatR;

namespace SistemaGestionTramites.Application.Queries;

public record DownloadTramiteDocumentQuery(
    Guid TramiteId,
    Guid DocumentId
) : IRequest<(Stream Stream, string ContentType, string FileName)?>;

