using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Data;
using Srmp.Api.Entities;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.Repository
{
    [ScopedService]
    public class ServiceRequestRepository(AppDbContext dbContext) : IServiceRequestRepository
    {
        private static readonly Expression<Func<ServiceRequest, ServiceRequestDto>> ToDto = r => new ServiceRequestDto
        {
            Id = r.Id,
            Title = r.Title,
            Description = r.Description,
            Category = r.Category,
            Priority = r.Priority,
            Status = r.Status,
            CustomerId = r.CustomerId,
            CustomerName = (r.Customer.FirstName + " " + r.Customer.LastName).Trim(),
            AssignedToId = r.AssignedToId,
            AssignedToName = r.AssignedTo == null ? null : (r.AssignedTo.FirstName + " " + r.AssignedTo.LastName).Trim(),
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        };

        public async Task<PagedList<ServiceRequestDto>> GetPageAsync(RequestFilter filter, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = VisibleTo(filter.OwnerId);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var pattern = $"%{filter.Search.Trim().EscapeLikePattern()}%";
                query = query.Where(r =>
                    EF.Functions.ILike(r.Id, pattern, "\\") ||
                    EF.Functions.ILike(r.Title, pattern, "\\") ||
                    EF.Functions.ILike(r.Description, pattern, "\\"));
            }

            if (filter.Status is not null)
                query = query.Where(r => r.Status == filter.Status);

            if (filter.Category is not null)
                query = query.Where(r => r.Category == filter.Category);

            if (filter.Priority is not null)
                query = query.Where(r => r.Priority == filter.Priority);

            if (!string.IsNullOrWhiteSpace(filter.AssignedToId))
                query = query.Where(r => r.AssignedToId == filter.AssignedToId);

            if (filter.Open)
                query = query.Where(r => r.Status != RequestStatus.Resolved);

            if (filter.Unassigned)
                query = query.Where(r => r.AssignedToId == null);

            var ordered = filter.SortOrder == SortOrder.Asc
                ? query.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                : query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);

            return await PagedList<ServiceRequestDto>.CreateAsync(ordered.Select(ToDto), page, pageSize, cancellationToken);
        }

        public async Task<ServiceRequestDto> GetAsync(string id, string? ownerId, CancellationToken cancellationToken)
        {
            // someone else's request is "not found", so its existence is not revealed
            return await VisibleTo(ownerId).Where(r => r.Id == id).Select(ToDto).SingleOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Service request not found.");
        }

        public async Task<ServiceRequest> FindForUpdateAsync(string id, CancellationToken cancellationToken)
        {
            return await dbContext.ServiceRequests.SingleOrDefaultAsync(r => r.Id == id, cancellationToken)
                ?? throw new NotFoundException("Service request not found.");
        }

        public async Task<User> FindUserAsync(string id, CancellationToken cancellationToken)
        {
            return await dbContext.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken)
                ?? throw new UnauthorizedException("Your account no longer exists.");
        }

        public async Task<User?> FindAdministratorAsync(string id, CancellationToken cancellationToken)
        {
            var roleName = nameof(AppRole.Administrator);
            return await dbContext.Users.SingleOrDefaultAsync(u => u.Id == id && dbContext.UserRoles.Any(userRole =>
                userRole.UserId == u.Id &&
                dbContext.Roles.Any(role => role.Id == userRole.RoleId && role.Name == roleName)), cancellationToken);
        }

        public void Add(ServiceRequest request) => dbContext.ServiceRequests.Add(request);

        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("Someone else changed this request. Reload it and try again.");
            }
        }

        private IQueryable<ServiceRequest> VisibleTo(string? ownerId)
        {
            var query = dbContext.ServiceRequests.AsNoTracking();
            return ownerId is null ? query : query.Where(r => r.CustomerId == ownerId);
        }
    }
}
