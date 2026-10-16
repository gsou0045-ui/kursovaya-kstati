using System.Net.Http.Json;
using System.Text.Json;
namespace LibraryClient.Services;
public class ApiClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true
    };
    public int CurrentUserId {get;set;} = 0;
    public string? CurrentUsername {get;set;}
    public string? CurrentFullName {get;set;}
    public string? CurrentRole {get;set;}
    public ApiClient(string baseUrl)
    {
        _http = new HttpClient {BaseAddress = new Uri(baseUrl)};
    }
    private void ApplyHeaders(HttpRequestMessage req)
    {
        if (CurrentUserId > 0)
            req.Headers.Add("X-User-Id", CurrentUserId.ToString());
    }
    public async Task<(int Status, T? Body)> GetAsync<T>(string url)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        ApplyHeaders(req);
        var resp = await _http.SendAsync(req);
        return await ReadResponse<T>(resp);
    }
    public async Task<(int Status, T? Body)> PostAsync<T>(string url, object body)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body)
        };
        ApplyHeaders(req);
        var resp = await _http.SendAsync(req);
        return await ReadResponse<T>(resp);
    }
    public async Task<(int Status, T? Body)> PutAsync<T>(string url, object body)
    {
        var req = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = JsonContent.Create(body)
        };
        ApplyHeaders(req);
        var resp = await _http.SendAsync(req);
        return await ReadResponse<T>(resp);
    }
    public async Task<(int Status, T? Body)> PatchAsync<T>(string url, object? body = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Patch, url);
        if (body is not null)
            req.Content = JsonContent.Create(body);
        ApplyHeaders(req);
        var resp = await _http.SendAsync(req);
        return await ReadResponse<T>(resp);
    }
    public async Task<int> DeleteAsync(string url)
    {
        var req = new HttpRequestMessage(HttpMethod.Delete, url);
        ApplyHeaders(req);
        var resp = await _http.SendAsync(req);
        return (int)resp.StatusCode;
    }
    private async Task<(int, T?)> ReadResponse<T>(HttpResponseMessage resp)
    {
        var status = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content))
            return (status, default);
        try
        {
            var body = JsonSerializer.Deserialize<T>(content, _json);
            return (status, body);
        }
        catch (JsonException)
        {
            return (status, default);
        }
    }
}