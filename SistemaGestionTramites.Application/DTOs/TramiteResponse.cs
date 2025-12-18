namespace SistemaGestionTramites.Application.DTOs;

public class TramiteResponse
{
    public Guid TramiteId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public Guid TramiteTypeId { get; set; }
    public string TramiteTypeName { get; set; } = string.Empty;
    public Guid ApplicantUserId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public byte Priority { get; set; }
    public byte StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public Guid? CurrentAreaId { get; set; }
    public string? CurrentAreaName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

