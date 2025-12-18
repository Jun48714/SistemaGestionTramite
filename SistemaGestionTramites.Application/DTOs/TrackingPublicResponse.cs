namespace SistemaGestionTramites.Application.DTOs;

public class TrackingPublicResponse
{
    public string TicketCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? CurrentAreaName { get; set; }
    public List<PublicTimelineItem> Timeline { get; set; } = new();
}

public class PublicTimelineItem
{
    public DateTime PerformedAt { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string? PublicNotes { get; set; }
    public string? AreaName { get; set; }
}

