namespace Srmp.Api.Features.ServiceRequests.Repository
{
    public static class RequestFilterExtensions
    {
        // carried into the next and previous links, so changing page keeps the search and filters
        public static List<KeyValuePair<string, string?>> ToQueryString(this RequestFilter filter)
        {
            var extra = new List<KeyValuePair<string, string?>>
            {
                new("sort_order", filter.SortOrder.ToString()),
                new("search", filter.Search),
                new("status", filter.Status?.ToString()),
                new("category", filter.Category?.ToString()),
                new("priority", filter.Priority?.ToString()),
                new("assigned_to", filter.AssignedToId),
                new("open", filter.Open ? "true" : null),
                new("unassigned", filter.Unassigned ? "true" : null)
            };

            return extra.Where(pair => !string.IsNullOrWhiteSpace(pair.Value)).ToList();
        }
    }
}
