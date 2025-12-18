namespace SistemaGestionTramites.Domain.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Username { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    IEnumerable<Guid> AreaIds { get; }
    bool IsInRole(string role);
    bool IsInArea(Guid areaId);
}

