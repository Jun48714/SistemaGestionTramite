namespace SistemaGestionTramites.Application.DTOs;

public class TramiteTypeDto
{
    public Guid TramiteTypeId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid? InitialAreaId { get; set; }
    public string? InitialAreaName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public byte DefaultPriority { get; set; }
    public int? SlaHours { get; set; }
    public Guid? CurrentWorkflowDefinitionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TramiteTypeFieldDto> Fields { get; set; } = new();
    public List<RequiredDocumentDto> RequiredDocuments { get; set; } = new();
}

public class CreateTramiteTypeRequest
{
    public Guid CategoryId { get; set; }
    public Guid? InitialAreaId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public byte DefaultPriority { get; set; } = 2;
    public int? SlaHours { get; set; }
}

public class UpdateTramiteTypeRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public byte DefaultPriority { get; set; }
    public int? SlaHours { get; set; }
    public Guid? InitialAreaId { get; set; }
}

