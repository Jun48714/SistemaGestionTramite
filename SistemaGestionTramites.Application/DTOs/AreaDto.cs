namespace SistemaGestionTramites.Application.DTOs;

public class AreaDto
{
    public Guid AreaId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentAreaId { get; set; }
    public string? ParentAreaName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAreaRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentAreaId { get; set; }
}

public class UpdateAreaRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentAreaId { get; set; }
    public bool IsActive { get; set; }
}

