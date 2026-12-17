using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Entities;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.Repository
{
    public interface IServiceRequestRepository
    {
        Task<PagedList<ServiceRequestDto>> GetPageAsync(RequestFilter filter, int page, int pageSize, CancellationToken cancellationToken);
        Task<ServiceRequestDto> GetAsync(string id, string? ownerId, CancellationToken cancellationToken);
        Task<ServiceRequest> FindForUpdateAsync(string id, CancellationToken cancellationToken);
        Task<User> FindUserAsync(string id, CancellationToken cancellationToken);
        Task<User?> FindAdministratorAsync(string id, CancellationToken cancellationToken);
        void Add(ServiceRequest request);
        Task SaveAsync(CancellationToken cancellationToken);
    }
}
