using Microsoft.AspNetCore.WebUtilities;
using Srmp.Api.Common.Models.Paginated;

namespace Srmp.Api.Extensions
{
    public static class PaginationExtensions
    {
        public static PaginatedResponse<T> ToPaginatedResponse<T>(
            this PagedList<T> pagedList,
            string path,
            IEnumerable<KeyValuePair<string, string?>>? extraQuery = null)
        {
            var extra = extraQuery?.ToList() ?? [];

            var meta = new PaginationMeta
            {
                CurrentPage = pagedList.CurrentPage,
                From = pagedList.Count == 0 ? null : (pagedList.CurrentPage - 1) * pagedList.PageSize + 1,
                To = pagedList.Count == 0 ? null : (pagedList.CurrentPage - 1) * pagedList.PageSize + pagedList.Count,
                LastPage = pagedList.TotalPages,
                Path = path,
                PerPage = pagedList.PageSize,
                Total = pagedList.TotalCount
            };

            var links = new PaginationLinks
            {
                First = BuildLink(path, 1, pagedList.PageSize, extra),
                Last = BuildLink(path, Math.Max(pagedList.TotalPages, 1), pagedList.PageSize, extra),
                Prev = pagedList.HasPrevious ? BuildLink(path, pagedList.CurrentPage - 1, pagedList.PageSize, extra) : null,
                Next = pagedList.HasNext ? BuildLink(path, pagedList.CurrentPage + 1, pagedList.PageSize, extra) : null
            };

            return new PaginatedResponse<T>(pagedList, meta, links);
        }

        private static string BuildLink(string path, int page, int pageSize, List<KeyValuePair<string, string?>> extra)
        {
            var query = new List<KeyValuePair<string, string?>>
            {
                new("page", page.ToString()),
                new("per_page", pageSize.ToString())
            };
            query.AddRange(extra);

            return QueryHelpers.AddQueryString(path, query);
        }
    }
}
