using HouseManagementSystem.Client.Services.DocumentService;
using HouseManagementSystem.Client.Services.EquipmentService;
using HouseManagementSystem.Client.Services.ExtraServices;
using HouseManagementSystem.Client.Services.FlatService;
using HouseManagementSystem.Client.Services.FloorService;
using HouseManagementSystem.Client.Services.HouseService;
using HouseManagementSystem.Client.Services.KeeperService;
using HouseManagementSystem.Client.Services.MaintenanceContactService;
using HouseManagementSystem.Client.Services.MaintenanceWorkService;
using HouseManagementSystem.Client.Services.ProblemService;
using HouseManagementSystem.Client.Services.Qualifications;
using HouseManagementSystem.Client.Services.RenovationNeedService;
using HouseManagementSystem.Client.Services.RepresentativeService;
using HouseManagementSystem.Client.Services.TenantService;
using HouseManagementSystem.Models;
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
            builder.Services.AddScoped<IFlatService, FlatService>();
            builder.Services.AddScoped<IEquipmentService, EquipmentService>();
            builder.Services.AddScoped<IFloorService, FloorService>();
            builder.Services.AddScoped<IDocumentService, DocumentService>();
            builder.Services.AddScoped<IRenovationNeedService, RenovationNeedService>();
            builder.Services.AddScoped<IProblemService, ProblemService>();
            builder.Services.AddScoped<IMaintenanceContactService, MaintenanceContactService>();
            builder.Services.AddScoped<IMaintenanceWorkService, MaintenanceWorkService>();
            builder.Services.AddScoped<IQualificationService, QualificationService>();
            builder.Services.AddScoped<ExtraServices>();


            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            builder.Services.AddBlazorBootstrap();
            await builder.Build().RunAsync();
        }
    }
}
