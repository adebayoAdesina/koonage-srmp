using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Enums;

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

        [FromQuery(Name = "sort_order")]
        public SortOrder? SortOrder { get; set; }
    }
}
