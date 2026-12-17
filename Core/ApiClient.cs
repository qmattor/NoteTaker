using System.Net.Http;
using System.Net.Http.Json;
using NoteTaker.Shared;

namespace NoteTaker.Core;

/// <summary>
/// Connects to the NoteTaker API over HTTP and returns the outline and pages as objects. Moving to the cloud later
/// means changing <see cref="BaseUrl"/>.
/// </summary>
public class ApiClient
{
    private const string BaseUrl = "http://localhost:5080";

    private readonly HttpClient _http = new() { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(3) };

    public List<OutlineItem> GetOutline()
    {
        return Get<List<OutlineItem>>("/outline") ?? new();
    }

    public Page GetPage(Guid id)
    {
        return Get<Page>("/pages/" + id) ?? throw new InvalidOperationException("The API returned an empty page.");
    }

    // Synchronous for now to keep the view models simple; local calls are fast.
    private T? Get<T>(string path)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, path);
        using HttpResponseMessage response = _http.Send(request);
        response.EnsureSuccessStatusCode();
        return response.Content.ReadFromJsonAsync<T>(PageJson.Options).GetAwaiter().GetResult();
    }
}
