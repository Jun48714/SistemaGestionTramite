namespace SistemaGestionTramites.Domain.Interfaces;

public interface IWorkflowEngineService
{
    Task<Guid> CreateTramiteAsync(
        Guid tramiteTypeId,
        Guid applicantUserId,
        string title,
        string? description,
        byte priority,
        Dictionary<string, object> fields,
        CancellationToken cancellationToken = default);
    
    Task PerformActionAsync(
        Guid tramiteId,
        string actionCode,
        Guid performedByUserId,
        string? notes = null,
        string? publicNotes = null,
        Guid? toAreaId = null,
        Guid? assignedToUserId = null,
        CancellationToken cancellationToken = default);
}

