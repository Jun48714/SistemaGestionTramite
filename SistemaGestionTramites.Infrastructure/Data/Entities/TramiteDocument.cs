using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteDocument
{
    public Guid DocumentId { get; set; }

    public Guid TramiteId { get; set; }

    public Guid? StepInstanceId { get; set; }

    public Guid DocumentTypeId { get; set; }

    public string FileName { get; set; } = null!;

    public string? ContentType { get; set; }

    public long FileSizeBytes { get; set; }

    public string StorageProvider { get; set; } = null!;

    public string StoragePath { get; set; } = null!;

    public string? Sha256 { get; set; }

    public int VersionNo { get; set; }

    public bool IsCurrent { get; set; }

    public Guid UploadedByUserId { get; set; }

    public DateTime UploadedAt { get; set; }

    public string? Notes { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual TramiteStepInstance? StepInstance { get; set; }

    public virtual Tramite Tramite { get; set; } = null!;

    public virtual AppUser UploadedByUser { get; set; } = null!;
}
