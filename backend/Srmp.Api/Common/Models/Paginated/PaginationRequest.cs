using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Srmp.Api.Common.Models.Paginated
{
    public class PaginationRequest
    {
        [FromQuery(Name = "page")]
        [DefaultValue(1)]
        [Range(1, 1_000_000, ErrorMessage = "Page must be between 1 and 1000000")]
        public int? Page { get; set; } = 1;

        [FromQuery(Name = "per_page")]
        [DefaultValue(15)]
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int? PageSize { get; set; } = 15;
    }
}
