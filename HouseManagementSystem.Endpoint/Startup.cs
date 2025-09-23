using HouseManagementSystem.Data;
using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.DocumentFolder;
using HouseManagementSystem.Logic.EquipmentFolder;
using HouseManagementSystem.Logic.FlatFolder;
using HouseManagementSystem.Logic.FloorFolder;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Logic.KeeperFolder;
using HouseManagementSystem.Logic.MaintananceContactFolder;
using HouseManagementSystem.Logic.MaintenanceWorkFolder;
using HouseManagementSystem.Logic.ProblemFolder;
using HouseManagementSystem.Logic.ProblemLogic;
using HouseManagementSystem.Logic.ProblemTypeFolder;
using HouseManagementSystem.Logic.QualificationFolder;
using HouseManagementSystem.Logic.RenovationNeedFolder;
using HouseManagementSystem.Logic.RenovationPlanFolder;
using HouseManagementSystem.Logic.RepresentativeFolder;
using HouseManagementSystem.Logic.RequiredInformationTypeFolder;
using HouseManagementSystem.Logic.TenantFolder;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.DocumentFOlder;
using HouseManagementSystem.Repository.EquipmentFolder;
using HouseManagementSystem.Repository.FlatDocumentFolder;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FlatTenantFolder;
using HouseManagementSystem.Repository.FloorFolder;
using HouseManagementSystem.Repository.HouseDocuments;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.HouseKeeperFolder;
using HouseManagementSystem.Repository.HouseRepresentativeFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.MaintananceWorkHouseFolder;
using HouseManagementSystem.Repository.MaintenanceContactQualificationFolder;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.ProblemTypeQualificationFolder;
using HouseManagementSystem.Repository.ProblemTypeRequiredInformationTypeFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using HouseManagementSystem.Repository.RenovationNeedFolder;
using HouseManagementSystem.Repository.RenovationPlanFolder;
using HouseManagementSystem.Repository.RepresentativeFolder;
using HouseManagementSystem.Repository.RequiredInformationTypeFolder;
using HouseManagementSystem.Repository.TenantFolder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.OpenApi.Models;

namespace HouseManagementSystem.Endpoint
{
    public class Startup
    {
        public IConfiguration Configuration { get; set; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
            #region Tables 
            services.AddTransient<HouseManagementSystemContext, HouseManagementSystemContext>();

            services.AddTransient<IFlatLogic, FlatLogic>();
            services.AddTransient<IFlatRepository, FlatRepository>();

            services.AddTransient<IEquipmentLogic, EquipmentLogic>();
            services.AddTransient<IEquipmentRepository, EquipmentRepository>();

            services.AddTransient<IFloorLogic, FloorLogic>();
            services.AddTransient<IFloorRepository, FloorRepository>();

            services.AddTransient<IHouseLogic, HouseLogic>();
            services.AddTransient<IHouseRepository, HouseRepository>();

            services.AddTransient<IKeeperLogic, KeeperLogic>();
            services.AddTransient<IKeeperRepository, KeeperRepository>();

            services.AddTransient<IMaintenanceContactLogic, MaintenanceContactLogic>();
            services.AddTransient<IMaintenanceContactContactRepository, MaintenanceContactRepository>();

            services.AddTransient<IMaintenanceWorkLogic, MaintenanceWorkLogic>();
            services.AddTransient<IMaintenanceWorkRepository, MaintenanceWorkRepository>();

            services.AddTransient<IProblemLogic, ProblemLogic>();
            services.AddTransient<IProblemRepository, ProblemRepository>();

            services.AddTransient<IProblemTypeLogic, ProblemTypeLogic>();
            services.AddTransient<IProblemTypeRepository, ProblemTypeRepository>();

            services.AddTransient<IQualificationLogic, QualificationLogic>();
            services.AddTransient<IQualificationRepository, QualificationRepository>();

            services.AddTransient<IRenovationNeedLogic, RenovationNeedLogic>();
            services.AddTransient<IRenovationNeedRepository, RenovationNeedRepository>();

            services.AddTransient<IRenovationPlanLogic, RenovationPlanLogic>();
            services.AddTransient<IRenovationPlanRepository, RenovationPlanRepository>();

            services.AddTransient<IRepresentativeLogic, RepresentativeLogic>();
            services.AddTransient<IRepresentativeRepository, RepresentativeRepository>();

            services.AddTransient<IRequiredInformationTypeLogic, RequiredInformationTypeLogic>();
            services.AddTransient<IRequiredInformationTypeRepository, RequiredInformationTypeRepository>();

            services.AddTransient<ITenantLogic, TenantLogic>();
            services.AddTransient<ITenantRepository, TenantRepository>();

            services.AddTransient<IDocumentLogic, DocumentLogic>();
            services.AddTransient<IDocumentRepository, DocumentRepository>();
            #endregion

            #region Connection Tables
            services.AddTransient<IFlatTenantRepository, FlatTenantRepository>();
            services.AddTransient<IHouseKeeperRepository, HouseKeeperRepository>();
            services.AddTransient<IHouseRepresentativeRepository, HouseRepresentativeRepository>();
            services.AddTransient<IMaintenanceContactQualificationRepository, MaintenanceContactQualificationRepository>();
            services.AddTransient<IProblemTypeQualificationRepository, ProblemTypeQualificationRepository>();
            services.AddTransient<IProblemTypeRequiredInformationTypeRepository, ProblemTypeRequiredInformationTypeRepository>();
            services.AddTransient<IHouseDocumentsRepository, HouseDocumentsRepository>();
            services.AddTransient<IFlatDocumentRepository, FlatDocumentRepository>();
            services.AddTransient<IMaintananceWorkHouseRepository, MaintananceWorkHouseRepository>();
            #endregion

            services.AddSignalR();
            services.AddControllers();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "HouseManagementSystem.Endpoint", Version = "v1" });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "HouseManagementSystem.Endpoint v1"));

            app.UseExceptionHandler(c => c.Run(async context =>
            {
                var exception = context.Features
                    .Get<IExceptionHandlerPathFeature>()
                    .Error;
                var response = new { Msg = exception.Message };
                await context.Response.WriteAsJsonAsync(response);
            }));

            

            //maybe somehow needed, requer a review
            app.UseCors(x => x
           .AllowCredentials()
           .AllowAnyMethod()
           .AllowAnyHeader()
           .WithOrigins("https://localhost:7039"));

            app.UseRouting();

            // app.UseAuthorization();
            // app.UseStaticFiles();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<SignalRHub>("/hub");
            });
        }
    }
}
