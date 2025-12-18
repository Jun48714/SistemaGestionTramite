namespace SistemaGestionTramites.Application.DTOs;

public class RequiredDocumentDto
{
    public Guid RequiredDocId { get; set; }
    public Guid TramiteTypeId { get; set; }
    public Guid DocumentTypeId { get; set; }
    public string DocumentTypeName { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int MinCount { get; set; }
    public int? MaxCount { get; set; }
}

public class CreateRequiredDocumentRequest
{
    public Guid DocumentTypeId { get; set; }
    public bool IsRequired { get; set; }
    public int MinCount { get; set; } = 1;
    public int? MaxCount { get; set; }
}

public class UpdateRequiredDocumentRequest
{
    public bool IsRequired { get; set; }
    public int MinCount { get; set; }
    public int? MaxCount { get; set; }
}

