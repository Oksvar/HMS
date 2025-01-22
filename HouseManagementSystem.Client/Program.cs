using HouseManagementSystem.Client.Services.HouseService;
using HouseManagementSystem.Client.Services.KeeperService;
using HouseManagementSystem.Client.Services.RepresentativeService;
using HouseManagementSystem.Client.Services.TenantService;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace HouseManagementSystem.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");


            //Services
            builder.Services.AddScoped<IRepresentativeService, RepresentativeService>();
            builder.Services.AddScoped<IHouseService, HouseService>();
            builder.Services.AddScoped<IKeeperService, KeeperService>();
            builder.Services.AddScoped<ITenantService, TenantService>();


            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
