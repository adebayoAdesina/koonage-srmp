using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Enums;

namespace Srmp.Api.Features.Users.GetUsers
{
    public class GetUsersRequest : PaginationRequest
    {
        [FromQuery(Name = "search")]
        [MaxLength(100)]
        public string? Search { get; set; }

        [FromQuery(Name = "role")]
        public AppRole? Role { get; set; }

        [FromQuery(Name = "sort_order")]
        public SortOrder? SortOrder { get; set; }
    }
}
