namespace SistemaGestionTramites.Application.DTOs;

public class InboxItemResponse
{
    public Guid AssignmentId { get; set; }
    public Guid TramiteId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public byte Priority { get; set; }
    public byte StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? TramiteTypeName { get; set; }
    public string? CurrentAreaName { get; set; }
    public string? AssignedToUserName { get; set; }
    public byte? AssignmentStatusId { get; set; }
    public string StepName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
}

