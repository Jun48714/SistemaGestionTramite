namespace SistemaGestionTramites.Application.DTOs;

public class CreateTramiteRequest
{
    public Guid TramiteTypeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public byte Priority { get; set; } = 2; // 1=alta, 2=normal, 3=baja
    public Dictionary<string, object> Fields { get; set; } = new();
}

