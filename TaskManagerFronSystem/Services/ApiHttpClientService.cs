using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;

namespace TaskManagerFronSystem.Services;

public class ApiHttpClientService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public ApiHttpClientService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    // ✅ Automatically attach JWT token to Authorization header
    private async Task AddAuthHeaderAsync()
    {
        var token = await _localStorage.GetItemAsStringAsync("authToken");
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    // ✅ GET
    public async Task<T?> GetAsync<T>(string url)
    {
        await AddAuthHeaderAsync();
        var response = await _http.GetAsync(url);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            Console.WriteLine("⚠️ Unauthorized: JWT may be missing or expired.");
            return default;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    // ✅ POST
    public async Task<HttpResponseMessage> PostAsync<T>(string url, T body)
    {
        await AddAuthHeaderAsync();
        return await _http.PostAsJsonAsync(url, body);
    }

    // ✅ PUT (with body)
    public async Task<HttpResponseMessage> PutAsync<T>(string url, T body)
    {
        await AddAuthHeaderAsync();
        return await _http.PutAsJsonAsync(url, body);
    }

    // ✅ PUT (no body)
    public async Task<HttpResponseMessage> PutAsync(string url)
    {
        await AddAuthHeaderAsync();
        return await _http.PutAsync(url, null);
    }

    // ✅ DELETE
    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        await AddAuthHeaderAsync();
        return await _http.DeleteAsync(url);
    }
}
