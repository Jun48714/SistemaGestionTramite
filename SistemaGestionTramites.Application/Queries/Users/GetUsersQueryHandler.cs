using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Queries.Users;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public GetUsersQueryHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.AppUsers.AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        var users = await query
            .Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                DocumentNumber = u.DocumentNumber,
                Phone = u.Phone,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Cargar roles y áreas para cada usuario
        var userIds = users.Select(u => u.UserId).ToList();
        var usersWithRoles = await _context.AppUsers
            .Include(u => u.Roles)
            .Where(u => userIds.Contains(u.UserId))
            .ToListAsync(cancellationToken);

        foreach (var user in users)
        {
            var userWithRoles = usersWithRoles.FirstOrDefault(u => u.UserId == user.UserId);
            user.Roles = userWithRoles?.Roles.Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                Name = r.Name,
                Description = r.Description
            }).ToList() ?? new List<RoleDto>();

            user.Areas = await _context.UserAreas
                .Where(ua => ua.UserId == user.UserId)
                .Join(_context.Areas, ua => ua.AreaId, a => a.AreaId, (ua, a) => new { ua, a })
                .Select(x => new UserAreaDto
                {
                    UserAreaId = x.ua.UserAreaId,
                    AreaId = x.ua.AreaId,
                    AreaName = x.a.Name,
                    IsPrimary = x.ua.IsPrimary,
                    IsActive = x.ua.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        return users;
    }
}

