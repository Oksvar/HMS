using HouseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseManagementSystem.Data
{
    public class HouseManagementSystemContext : DbContext
    {
        public DbSet<House> Houses { get; set; }
        public DbSet<Flat> Flats { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<FlatTenant> FlatTenants { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<HouseKeeper> HouseKeepers { get; set; }
        public DbSet<HouseRepresentative> HouseRepresentatives { get; set; }
        public DbSet<Representative> Representatives { get; set; }
        public DbSet<Keeper> Keepers { get; set; }
        public DbSet<MaintenanceContact> MaintenanceContacts { get; set; }
        public DbSet<MaintenanceContactQualification> MaintenanceContactQualifications { get; set; }
        public DbSet<MaintenanceWork> MaintenanceWorks { get; set; }
        public DbSet<Problem> Problems { get; set; }
        public DbSet<ProblemType> ProblemTypes { get; set; }
        public DbSet<ProblemTypeQualification> ProblemTypeQualifications { get; set; }
        public DbSet<ProblemTypeRequiredInformationType> ProblemTypeRequiredInformationTypes { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<RenovationNeed> RenovationNeeds { get; set; }
        public DbSet<RenovationPlan> RenovationPlans { get; set; }
        public DbSet<RequiredInformationType> RequiredInformationTypes { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public HouseManagementSystemContext()
        {
            Database?.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder != null && !optionsBuilder.IsConfigured)
            {
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DbSetHouseHold.mdf;Integrated Security=True";
                optionsBuilder.UseLazyLoadingProxies().UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Need to create Connections here


            base.OnModelCreating(modelBuilder);
        }

    }
}
