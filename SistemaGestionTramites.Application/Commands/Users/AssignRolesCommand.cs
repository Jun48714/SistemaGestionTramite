using MediatR;

namespace SistemaGestionTramites.Application.Commands.Users;

public class AssignRolesCommand : IRequest
{
    public Guid UserId { get; set; }
    public List<Guid> RoleIds { get; set; }

    public AssignRolesCommand(Guid userId, List<Guid> roleIds)
    {
        UserId = userId;
        RoleIds = roleIds;
    }
}

