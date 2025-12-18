using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Commands.Users;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public DeleteUserCommandHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        // Eliminar relaciones - cargar usuario con relaciones
        await _context.Entry(user).Collection(u => u.Roles).LoadAsync(cancellationToken);
        await _context.Entry(user).Collection(u => u.UserAreas).LoadAsync(cancellationToken);
        
        user.Roles.Clear();

        var userAreas = await _context.UserAreas
            .Where(ua => ua.UserId == request.UserId)
            .ToListAsync(cancellationToken);
        _context.UserAreas.RemoveRange(userAreas);

        _context.AppUsers.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

