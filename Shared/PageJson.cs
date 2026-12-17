using System.Text.Json;
using System.Text.Json.Serialization;

namespace NoteTaker.Shared;

/// <summary>JSON settings shared by whatever serves pages and whatever reads them.</summary>
public static class PageJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };
}
