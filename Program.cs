using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;
using Parsonious;
using Parsonious.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

/*Scoped Services*/
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

/*Singleton Services*/


/*Transient Services Or Other*/
builder.Services.AddTransient<EDI837Parser>();
builder.Services.AddMudServices();


await builder.Build().RunAsync();
