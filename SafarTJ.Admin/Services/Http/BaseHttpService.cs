using SafarTJ.Admin.Models.Common;
using System.Net.Http.Json;
using System.Text.Json;

namespace SafarTJ.Admin.Services.Http;

public abstract class BaseHttpService(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected async Task<T> GetAsync<T>(string url)
    {
        var response = await http.GetAsync(url);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }

    protected async Task<T> PostAsync<T>(string url, object? body = null)
    {
        var response = await http.PostAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }

    protected async Task PostAsync(string url, object? body = null)
    {
        var response = await http.PostAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
    }

    protected async Task PatchAsync(string url, object body)
    {
        var response = await http.PatchAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
    }

    protected async Task PutAsync(string url, object body)
    {
        var response = await http.PutAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        ProblemDetails? problem = null;
        try { problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(JsonOptions); }
        catch { /* ignore */ }

        var message = problem?.GetErrorSummary() ?? response.ReasonPhrase ?? "Ошибка сервера";
        throw new ApiException((int)response.StatusCode, message);
    }
}
