using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TaskManagerFronSystem;
using TaskManagerFronSystem.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// ✅ Add root components (attach App.razor to div#app)
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ✅ Register services
builder.Services.AddScoped<ApiHttpClientService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddBlazoredLocalStorage();

// ✅ Configure backend base address
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5217/") // your backend API
});

await builder.Build().RunAsync();