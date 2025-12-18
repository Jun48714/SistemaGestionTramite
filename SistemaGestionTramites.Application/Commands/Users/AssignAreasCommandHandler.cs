using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Commands.Users;

public class AssignAreasCommandHandler : IRequestHandler<AssignAreasCommand>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public AssignAreasCommandHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task Handle(AssignAreasCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        // Eliminar áreas actuales
        var currentAreas = await _context.UserAreas
            .Where(ua => ua.UserId == request.UserId)
            .ToListAsync(cancellationToken);
        _context.UserAreas.RemoveRange(currentAreas);

        // Agregar nuevas áreas
        foreach (var areaId in request.AreaIds)
        {
            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == areaId, cancellationToken);

            if (!areaExists)
            {
                throw new InvalidOperationException($"El área con ID {areaId} no existe");
            }

            _context.UserAreas.Add(new UserArea
            {
                UserAreaId = Guid.NewGuid(),
                UserId = request.UserId,
                AreaId = areaId,
                IsPrimary = request.PrimaryAreaId == areaId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}

