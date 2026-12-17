using System.Text.Json.Serialization;

namespace Srmp.Api.Common.Models.Paginated
{
    public class PaginatedResponse<T>(List<T> data, PaginationMeta meta, PaginationLinks links)
    {
        [JsonPropertyName("data")]
        public List<T> Data { get; } = data;

        [JsonPropertyName("meta")]
        public PaginationMeta Meta { get; } = meta;

        [JsonPropertyName("links")]
        public PaginationLinks Links { get; } = links;
    }
}
