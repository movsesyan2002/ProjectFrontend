using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using TaskManagerDomain.Dtos.TaskDto;
using TaskManagmentShared.Dtos.TaskDto;

namespace TaskManagerFronSystem.Services
{
    public class TaskService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;

        public TaskService(HttpClient http, ILocalStorageService localStorage)
        {
            _http = http;
            _localStorage = localStorage;
        }

        // 🔑 Add Authorization header with token
        private async Task AddAuthHeaderAsync()
        {
            var token = await _localStorage.GetItemAsStringAsync("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // 📋 Get all tasks (Admin only)
        public async Task<List<TaskDto>?> GetAllAsync()
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<List<TaskDto>>("api/Task");
        }

        // 🔍 Get task by ID
        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<TaskDto>($"api/Task/{id}");
        }

        // ➕ Create task (Admin only)
        public async Task<bool> CreateAsync(CreateTaskDto dto)
        {
            await AddAuthHeaderAsync();
            var response = await _http.PostAsJsonAsync("api/Task", dto);
            return response.IsSuccessStatusCode;
        }

        // ✏️ Update task (Admin only)
        public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
        {
            await AddAuthHeaderAsync();
            var response = await _http.PutAsJsonAsync($"api/Task/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        // ❌ Delete task (Admin only)
        public async Task<bool> DeleteAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _http.DeleteAsync($"api/Task/{id}");
            return response.IsSuccessStatusCode;
        }

        // ✅ Get all completed tasks
        public async Task<List<TaskDto>?> GetCompletedAsync()
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<List<TaskDto>>("api/Task/completed");
        }

        // 📅 Get tasks by date range
        public async Task<List<TaskDto>?> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<List<TaskDto>>(
                $"api/Task/range?from={from:O}&to={to:O}");
        }
    }
}
