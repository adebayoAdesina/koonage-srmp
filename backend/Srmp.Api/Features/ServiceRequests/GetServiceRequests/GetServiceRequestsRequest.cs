using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Enums;
using Srmp.Api.Features.ServiceRequests.Repository;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequests
{
    public class GetServiceRequestsRequest : PaginationRequest
    {
        [FromQuery(Name = "search")]
        [MaxLength(100)]
        public string? Search { get; set; }

        [FromQuery(Name = "status")]
        [EnumDataType(typeof(RequestStatus))]
        public RequestStatus? Status { get; set; }

        [FromQuery(Name = "category")]
        [EnumDataType(typeof(RequestCategory))]
        public RequestCategory? Category { get; set; }

        [FromQuery(Name = "priority")]
        [EnumDataType(typeof(RequestPriority))]
        public RequestPriority? Priority { get; set; }

        [FromQuery(Name = "assigned_to")]
        [MaxLength(450)]
        public string? AssignedToId { get; set; }

        // any status other than Resolved
        [FromQuery(Name = "open")]
        public bool? Open { get; set; }

        [FromQuery(Name = "unassigned")]
        public bool? Unassigned { get; set; }

        [FromQuery(Name = "sort_order")]
        public SortOrder? SortOrder { get; set; }

        public RequestFilter ToFilter(string? ownerId)
        {
            return new RequestFilter(ownerId, Search, Status, Category, Priority, AssignedToId,
                Open ?? false, Unassigned ?? false,
                SortOrder ?? Enums.SortOrder.Desc);
        }
    }
}
