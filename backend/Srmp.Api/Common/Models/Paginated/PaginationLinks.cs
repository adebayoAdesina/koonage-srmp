using System.Text.Json.Serialization;

namespace Srmp.Api.Common.Models.Paginated
{
    public class PaginationLinks
    {
        [JsonPropertyName("first")]
        public string First { get; set; } = string.Empty;

        [JsonPropertyName("last")]
        public string Last { get; set; } = string.Empty;

        [JsonPropertyName("prev")]
        public string? Prev { get; set; }

        [JsonPropertyName("next")]
        public string? Next { get; set; }
    }
}
