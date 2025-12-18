namespace SistemaGestionTramites.Application.DTOs;

public class PerformActionRequest
{
    public string ActionCode { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? PublicNotes { get; set; }
    public Guid? ToAreaId { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

