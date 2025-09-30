using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using MyApp.Client;
using MyApp.Client.Services;
using System.Net.Http;
var builder = WebAssemblyHostBuilder.CreateDefault(args);


// HttpClient
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// MudBlazor
builder.Services.AddMudServices();

// EmployeeService
builder.Services.AddScoped<EmployeeService>();

await builder.Build().RunAsync();
