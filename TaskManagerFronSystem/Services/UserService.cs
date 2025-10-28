using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using TaskManagerDomain.Dtos.UserDtos;
using TaskManagmentShared.Dtos.TaskDto;

namespace TaskManagerFronSystem.Services
{
    public class UserService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _nav;

        public UserService(HttpClient http, ILocalStorageService localStorage, NavigationManager nav)
        {
            _http = http;
            _localStorage = localStorage;
            _nav = nav;
        }

        // 🔑 Add Bearer Token to HTTP Header
        private async Task AddAuthHeaderAsync()
        {
            var token = await _localStorage.GetItemAsStringAsync("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // 🧾 Register user
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/register", dto);
            return response.IsSuccessStatusCode;
        }

        // 🔐 Login user and store token
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/login", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null)
            {
                await _localStorage.SetItemAsync("authToken", result.AccessToken);
                _nav.NavigateTo("/tasks");
            }

            return result;
        }

        // 🚪 Logout
        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            _nav.NavigateTo("/login");
        }

        // 🧩 Get token manually if needed
        public async Task<string?> GetTokenAsync()
        {
            return await _localStorage.GetItemAsStringAsync("authToken");
        }

        // ✅ Get all tasks for a user
        public async Task<IEnumerable<TaskDto>?> GetAllUserTasksAsync(int userId)
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<IEnumerable<TaskDto>>($"api/User/{userId}/tasks");
        }

        // ✅ Get completed tasks for a user
        public async Task<IEnumerable<TaskDto>?> GetAllCompletedByUserIdAsync(int userId)
        {
            await AddAuthHeaderAsync();
            return await _http.GetFromJsonAsync<IEnumerable<TaskDto>>($"api/User/{userId}/tasks/completed");
        }

        // ✅ Add a task to user (Admin only)
        public async Task<bool> AddTaskAsync(int userId, TaskDto task)
        {
            await AddAuthHeaderAsync();
            var res = await _http.PostAsJsonAsync($"api/User/{userId}/tasks", task);
            return res.IsSuccessStatusCode;
        }

        // ✅ Mark task as completed
        public async Task<bool> MarkTaskAsCompletedAsync(int userId, int taskId)
        {
            await AddAuthHeaderAsync();
            var res = await _http.PutAsync($"api/User/{userId}/tasks/{taskId}/complete", null);
            return res.IsSuccessStatusCode;
        }
    }
}
