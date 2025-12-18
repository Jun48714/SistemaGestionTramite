namespace SistemaGestionTramites.Application.DTOs;

public class UploadDocumentRequest
{
    public Guid DocumentTypeId { get; set; }
    public string? Notes { get; set; }
}

public class TramiteDocumentDto
{
    public Guid DocumentId { get; set; }
    public Guid TramiteId { get; set; }
    public Guid DocumentTypeId { get; set; }
    public string DocumentTypeName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string? Sha256Hash { get; set; }
    public string? Notes { get; set; }
    public DateTime UploadedAt { get; set; }
    public Guid UploadedByUserId { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
}

