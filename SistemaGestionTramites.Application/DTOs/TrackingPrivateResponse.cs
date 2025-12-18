namespace SistemaGestionTramites.Application.DTOs;

public class TrackingPrivateResponse
{
    public Guid TramiteId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? CurrentAreaName { get; set; }
    public List<PrivateTimelineItem> Timeline { get; set; } = new();
    public List<AssignmentItem> Assignments { get; set; } = new();
    public List<DocumentItem> Documents { get; set; } = new();
}

public class PrivateTimelineItem
{
    public DateTime PerformedAt { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string PerformedByName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? PublicNotes { get; set; }
    public string? FromAreaName { get; set; }
    public string? ToAreaName { get; set; }
}

public class AssignmentItem
{
    public Guid AssignmentId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public string? AssignedToName { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class DocumentItem
{
    public Guid DocumentId { get; set; }
    public string DocumentTypeName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
}

