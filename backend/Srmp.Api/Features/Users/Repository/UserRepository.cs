using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Data;
using Srmp.Api.Entities;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.Repository
{
    [ScopedService]
    public class UserRepository(AppDbContext dbContext, UserManager<User> userManager) : IUserRepository
    {
        public async Task<UserDto> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return await ToDtoAsync(await FindAsync(id));
        }

        public async Task<PagedList<UserDto>> GetAllAsync(UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = dbContext.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var pattern = $"%{filter.Search.Trim().EscapeLikePattern()}%";
                query = query.Where(u =>
                    EF.Functions.ILike(u.FirstName + " " + u.LastName, pattern, "\\") ||
                    EF.Functions.ILike(u.Email!, pattern, "\\"));
            }

            if (filter.Role is not null)
            {
                var roleName = filter.Role.Value.ToString();
                query = query.Where(u => dbContext.UserRoles.Any(userRole =>
                    userRole.UserId == u.Id &&
                    dbContext.Roles.Any(role => role.Id == userRole.RoleId && role.Name == roleName)));
            }

            var ordered = filter.SortOrder == SortOrder.Desc
                ? query.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName)
                : query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName);

            // id is the last sort key so people with the same name keep their order between pages
            var users = await PagedList<User>.CreateAsync(ordered.ThenBy(u => u.Id), page, pageSize, cancellationToken);
            var userIds = users.Select(u => u.Id).ToList();

            // one query for the roles of this page only
            var roles = await (
                from userRole in dbContext.UserRoles
                where userIds.Contains(userRole.UserId)
                join role in dbContext.Roles on userRole.RoleId equals role.Id
                select new { userRole.UserId, role.Name })
                .ToDictionaryAsync(x => x.UserId, x => x.Name!, cancellationToken);

            var dtos = users.Select(user =>
            {
                var dto = user.Adapt<UserDto>();
                dto.Role = roles[user.Id];
                return dto;
            }).ToList();

            return new PagedList<UserDto>(dtos, users.TotalCount, page, pageSize);
        }

        public async Task<List<TeamMemberDto>> GetTeamAsync(CancellationToken cancellationToken = default)
        {
            var roleName = nameof(AppRole.Administrator);
            var members = await dbContext.Users
                .Where(u => dbContext.UserRoles.Any(userRole =>
                    userRole.UserId == u.Id &&
                    dbContext.Roles.Any(role => role.Id == userRole.RoleId && role.Name == roleName)))
                .Select(u => new TeamMemberDto(
                    u.Id,
                    (u.FirstName + " " + u.LastName).Trim(),
                    u.Email!,
                    dbContext.ServiceRequests.Count(r => r.AssignedToId == u.Id && r.Status != RequestStatus.Resolved),
                    dbContext.ServiceRequests.Count(r => r.AssignedToId == u.Id && r.Status == RequestStatus.Resolved)))
                .ToListAsync(cancellationToken);

            return [.. members.OrderByDescending(member => member.Open).ThenBy(member => member.FullName)];
        }

        public async Task<UserDto> UpdateNameAsync(string id, string fullName, CancellationToken cancellationToken = default)
        {
            var user = await FindAsync(id);
            (user.FirstName, user.LastName) = fullName.SplitFullName();

            var updated = await userManager.UpdateAsync(user);
            if (!updated.Succeeded)
            {
                throw new ConflictException("Your account could not be updated. Please try again.");
            }

            return await ToDtoAsync(user);
        }

        private async Task<User> FindAsync(string id)
        {
            return await userManager.FindByIdAsync(id) ?? throw new NotFoundException("User not found.");
        }

        private async Task<UserDto> ToDtoAsync(User user)
        {
            var dto = user.Adapt<UserDto>();
            dto.Role = (await userManager.GetRolesAsync(user)).Single();
            return dto;
        }
    }
}
