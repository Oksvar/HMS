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
            //Sample data can be added here

            //Need to create Connections here

            /*** Tenant-Flat M2M ***/
            modelBuilder.Entity<FlatTenant>().HasKey(pt => new { pt.FlatId, pt.TenantId });
            modelBuilder.Entity<FlatTenant>().HasOne(pt => pt.Flats).WithMany(pt => pt.FlatTenants).HasForeignKey(pt => pt.FlatId);
            modelBuilder.Entity<FlatTenant>().HasOne(pt => pt.Tenants).WithMany(pt => pt.FlatTenants).HasForeignKey(pt => pt.TenantId);

            /*** House-Keeper M2M ***/
            modelBuilder.Entity<HouseKeeper>().HasKey(pt => new { pt.HouseId, pt.KeeperId });
            modelBuilder.Entity<HouseKeeper>().HasOne(pt => pt.Houses).WithMany(pt => pt.HouseKeepers).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<HouseKeeper>().HasOne(pt => pt.Keepers).WithMany(pt => pt.HouseKeepers).HasForeignKey(pt => pt.KeeperId);

            /*** House-Representative M2M ***/
            modelBuilder.Entity<HouseRepresentative>().HasKey(pt => new { pt.HouseId, pt.RepresentativeId });
            modelBuilder.Entity<HouseRepresentative>().HasOne(pt => pt.Houses).WithMany(pt => pt.HouseRepresentatives).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<HouseRepresentative>().HasOne(pt => pt.Representatives).WithMany(pt => pt.HouseRepresentatives).HasForeignKey(pt => pt.RepresentativeId);

            /*** Flat-Floor M2O ***/

            modelBuilder.Entity<Flat>(entity =>
            {
                entity.HasOne(flat => flat.Floors)
                .WithMany(floor => floor.Flats)
                .HasForeignKey(flat => flat.Floorid)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Floor-House M2O ***/

            modelBuilder.Entity<Floor>(entity =>
            {
                entity.HasOne(floor => floor.Houses)
                .WithMany(house => house.Floors)
                .HasForeignKey(floor => floor.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Equipment-Floor M2O ***/

            modelBuilder.Entity<Equipment>(entity =>
            {
                entity.HasOne(equipment => equipment.Floors)
                .WithMany(floor => floor.Equipments)
                .HasForeignKey(equipment => equipment.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Flat-House M2O ***/

            modelBuilder.Entity<Flat>(entity =>
            {
                entity.HasOne(flat => flat.House)
                .WithMany(house => house.Flats)
                .HasForeignKey(flat => flat.Houseid)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** RenovationNeed-House M2O ***/

            modelBuilder.Entity<RenovationNeed>(entity =>
            {
                entity.HasOne(renovationNeed => renovationNeed.Houses)
                .WithMany(house => house.RenovationNeeds)
                .HasForeignKey(renovationNeed => renovationNeed.Houseid)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** RenovationPlan-RenovationNeed M2O ***/

            modelBuilder.Entity<RenovationPlan>(entity =>
            {
                entity.HasOne(renovationPlan => renovationPlan.RenovationNeeds)
                .WithMany(renovationNeed => renovationNeed.RenovationPlans)
                .HasForeignKey(renovationPlan => renovationPlan.RenovationNeednId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceContact-Qualification M2M ***/

            modelBuilder.Entity<MaintenanceContactQualification>().HasKey(pt => new { pt.MaintenanceContactId, pt.QualificationId });
            modelBuilder.Entity<MaintenanceContactQualification>().HasOne(pt => pt.MaintenanceContacts).WithMany(pt => pt.MaintenanceContactQualifications).HasForeignKey(pt => pt.MaintenanceContactId);
            modelBuilder.Entity<MaintenanceContactQualification>().HasOne(pt => pt.Qualifications).WithMany(pt => pt.MaintenanceContactQualifications).HasForeignKey(pt => pt.QualificationId);

            /*** ProblemType-Qualification M2M ***/

            modelBuilder.Entity<ProblemTypeQualification>().HasKey(pt => new { pt.ProblemTypeId, pt.QualificationId });
            modelBuilder.Entity<ProblemTypeQualification>().HasOne(pt => pt.ProblemTypes).WithMany(pt => pt.ProblemTypeQualifications).HasForeignKey(pt => pt.ProblemTypeId);
            modelBuilder.Entity<ProblemTypeQualification>().HasOne(pt => pt.Qualifications).WithMany(pt => pt.ProblemTypeQualifications).HasForeignKey(pt => pt.QualificationId);

            /*** ProblemType-RequiredInformationType M2M ***/

            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasKey(pt => new { pt.ProblemTypeId, pt.RequiredInformationId });
            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasOne(pt => pt.ProblemTypes).WithMany(pt => pt.ProblemTypeRequiredInformationTypes).HasForeignKey(pt => pt.ProblemTypeId);
            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasOne(pt => pt.RequiredInformationTypes).WithMany(pt => pt.ProblemTypeRequiredInformationTypes).HasForeignKey(pt => pt.RequiredInformationId);

            /*** Problem-ProblemType M2M ***/

            modelBuilder.Entity<Problem>(entity =>
            {
                entity.HasOne(problem => problem.ProblemTypes)
                .WithMany(problemType => problemType.Problems)
                .HasForeignKey(problem => problem.ProblemTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Problem-House M2O ***/

            modelBuilder.Entity<Problem>(entity =>
            {
                entity.HasOne(problem => problem.Houses)
                .WithMany(house => house.Problems)
                .HasForeignKey(problem => problem.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}