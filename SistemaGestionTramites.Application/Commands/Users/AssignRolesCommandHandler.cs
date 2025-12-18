using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Commands.Users;

public class AssignRolesCommandHandler : IRequestHandler<AssignRolesCommand>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public AssignRolesCommandHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task Handle(AssignRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }


        // Agregar nuevos roles usando la relación muchos-a-muchos
        var roles = await _context.Roles
            .Where(r => request.RoleIds.Contains(r.RoleId))
            .ToListAsync(cancellationToken);

        if (roles.Count != request.RoleIds.Count)
        {
            throw new InvalidOperationException("Uno o más roles no existen");
        }

        // Obtener el usuario con sus roles cargados
        var userWithRoles = await _context.AppUsers
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (userWithRoles == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        // Limpiar roles actuales y agregar nuevos
        userWithRoles.Roles.Clear();
        foreach (var role in roles)
        {
            userWithRoles.Roles.Add(role);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}

