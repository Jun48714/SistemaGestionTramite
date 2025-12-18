using MediatR;

namespace SistemaGestionTramites.Application.Commands.Users;

public class AssignAreasCommand : IRequest
{
    public Guid UserId { get; set; }
    public List<Guid> AreaIds { get; set; }
    public Guid? PrimaryAreaId { get; set; }

    public AssignAreasCommand(Guid userId, List<Guid> areaIds, Guid? primaryAreaId = null)
    {
        UserId = userId;
        AreaIds = areaIds;
        PrimaryAreaId = primaryAreaId;
    }
}

