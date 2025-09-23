using HouseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseManagementSystem.Data
{
    public class HouseManagementSystemContext : DbContext
    {
        public DbSet<DocumentS> Documents { get; set; }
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
        public DbSet<HouseDocument> HouseDocuments { get; set; }
        public DbSet<FlatDocument> FlatDocuments { get; set; }
        public DbSet<MaintenanceWorkHouse> MaintenanceWorkHouses { get; set; }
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

            /*** String Convert ***/
            modelBuilder.Entity<MaintenanceWork>().Property(m => m.Status).HasConversion<string>();
            /*** Tenant-Flat M2M ***/
            modelBuilder.Entity<FlatTenant>().HasKey(pt => new { pt.FlatId, pt.TenantId });
            modelBuilder.Entity<FlatTenant>().HasOne(pt => pt.Flat).WithMany(pt => pt.FlatTenants).HasForeignKey(pt => pt.FlatId);
            modelBuilder.Entity<FlatTenant>().HasOne(pt => pt.Tenant).WithMany(pt => pt.FlatTenants).HasForeignKey(pt => pt.TenantId);

            /*** House-Keeper M2M ***/
            modelBuilder.Entity<HouseKeeper>().HasKey(pt => new { pt.HouseId, pt.KeeperId });
            modelBuilder.Entity<HouseKeeper>().HasOne(pt => pt.House).WithMany(pt => pt.HouseKeepers).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<HouseKeeper>().HasOne(pt => pt.Keeper).WithMany(pt => pt.HouseKeepers).HasForeignKey(pt => pt.KeeperId);

            /*** House-Representative M2M ***/
            modelBuilder.Entity<HouseRepresentative>().HasKey(pt => new { pt.HouseId, pt.RepresentativeId });
            modelBuilder.Entity<HouseRepresentative>().HasOne(pt => pt.House).WithMany(pt => pt.HouseRepresentatives).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<HouseRepresentative>().HasOne(pt => pt.Representative).WithMany(pt => pt.HouseRepresentatives).HasForeignKey(pt => pt.RepresentativeId);

            /*** House-DocumentS M2M ***/
            modelBuilder.Entity<HouseDocument>().HasKey(pt => new { pt.HouseId, pt.DocumentId });
            modelBuilder.Entity<HouseDocument>().HasOne(pt => pt.House).WithMany(pt => pt.HouseDocuments).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<HouseDocument>().HasOne(pt => pt.Document).WithMany(pt => pt.HouseDocuments).HasForeignKey(pt => pt.DocumentId);

            /*** Flat-DocumentS M2M ***/
            modelBuilder.Entity<FlatDocument>().HasKey(pt => new { pt.FlatId, pt.DocumentId });
            modelBuilder.Entity<FlatDocument>().HasOne(pt => pt.Flat).WithMany(pt => pt.FlatDocuments).HasForeignKey(pt => pt.FlatId);
            modelBuilder.Entity<FlatDocument>().HasOne(pt => pt.Document).WithMany(pt => pt.FlatDocuments).HasForeignKey(pt => pt.DocumentId);

            /*** Flat-Floor M2O ***/

            modelBuilder.Entity<Flat>(entity =>
            {
                entity.HasOne(flat => flat.Floor)
                .WithMany(floor => floor.Flats)
                .HasForeignKey(flat => flat.FloorId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Floor-House M2O ***/

            modelBuilder.Entity<Floor>(entity =>
            {
                entity.HasOne(floor => floor.House)
                .WithMany(house => house.Floors)
                .HasForeignKey(floor => floor.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Equipment-Floor M2O ***/

            modelBuilder.Entity<Equipment>(entity =>
            {
                entity.HasOne(equipment => equipment.Floor)
                .WithMany(floor => floor.Equipments)
                .HasForeignKey(equipment => equipment.FloorId) //Why equipment has fk of itsself
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Equipment-House M2O ***/

            modelBuilder.Entity<Equipment>(entity =>
            {
                entity.HasOne(equipment => equipment.House)
                .WithMany(house => house.Equipments)
                .HasForeignKey(equipment => equipment.HouseId) //same as here why does the equipment contain FK of its self
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Flat-House M2O ***/

            modelBuilder.Entity<Flat>(entity =>
            {
                entity.HasOne(flat => flat.House)
                .WithMany(house => house.Flats)
                .HasForeignKey(flat => flat.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** RenovationNeed-House M2O ***/

            modelBuilder.Entity<RenovationNeed>(entity =>
            {
                entity.HasOne(renovationNeed => renovationNeed.House)
                .WithMany(house => house.RenovationNeeds)
                .HasForeignKey(renovationNeed => renovationNeed.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** RenovationPlan-RenovationNeed M2O ***/

            modelBuilder.Entity<RenovationPlan>(entity =>
            {
                entity.HasOne(renovationPlan => renovationPlan.RenovationNeed)
                .WithMany(renovationNeed => renovationNeed.RenovationPlans)
                .HasForeignKey(renovationPlan => renovationPlan.RenovationNeedId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceContact-Qualification M2M ***/

            modelBuilder.Entity<MaintenanceContactQualification>().HasKey(pt => new { pt.MaintenanceContactId, pt.QualificationId });
            modelBuilder.Entity<MaintenanceContactQualification>().HasOne(pt => pt.MaintenanceContact).WithMany(pt => pt.MaintenanceContactQualifications).HasForeignKey(pt => pt.MaintenanceContactId);
            modelBuilder.Entity<MaintenanceContactQualification>().HasOne(pt => pt.Qualification).WithMany(pt => pt.MaintenanceContactQualifications).HasForeignKey(pt => pt.QualificationId);

            /*** ProblemType-Qualification M2M ***/

            modelBuilder.Entity<ProblemTypeQualification>().HasKey(pt => new { pt.ProblemTypeId, pt.QualificationId });
            modelBuilder.Entity<ProblemTypeQualification>().HasOne(pt => pt.ProblemType).WithMany(pt => pt.ProblemTypeQualifications).HasForeignKey(pt => pt.ProblemTypeId);
            modelBuilder.Entity<ProblemTypeQualification>().HasOne(pt => pt.Qualification).WithMany(pt => pt.ProblemTypeQualifications).HasForeignKey(pt => pt.QualificationId);

            /*** ProblemType-RequiredInformationType M2M ***/

            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasKey(pt => new { pt.ProblemTypeId, pt.RequiredInformationTypeId });
            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasOne(pt => pt.ProblemType).WithMany(pt => pt.ProblemTypeRequiredInformationTypes).HasForeignKey(pt => pt.ProblemTypeId);
            modelBuilder.Entity<ProblemTypeRequiredInformationType>().HasOne(pt => pt.RequiredInformationType).WithMany(pt => pt.ProblemTypeRequiredInformationTypes).HasForeignKey(pt => pt.RequiredInformationTypeId);

            /*** MaintenanceWork-House M2M ***/
            modelBuilder.Entity<MaintenanceWorkHouse>().HasKey(pt => new { pt.HouseId, pt.MaintenanceWorkId });
            modelBuilder.Entity<MaintenanceWorkHouse>().HasOne(pt => pt.House).WithMany(pt => pt.MaintenanceWorkHouses).HasForeignKey(pt => pt.HouseId);
            modelBuilder.Entity<MaintenanceWorkHouse>().HasOne(pt => pt.MaintenanceWork).WithMany(pt => pt.MaintenanceWorkHouses).HasForeignKey(pt => pt.MaintenanceWorkId);

            /*** Problem-ProblemType M2M ***/

            modelBuilder.Entity<Problem>(entity =>
            {
                entity.HasOne(problem => problem.ProblemType)
                .WithMany(problemType => problemType.Problems)
                .HasForeignKey(problem => problem.ProblemTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** Problem-House M2O ***/

            modelBuilder.Entity<Problem>(entity =>
            {
                entity.HasOne(problem => problem.House)
                .WithMany(house => house.Problems)
                .HasForeignKey(problem => problem.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceWork-Equipment M2O ***/

            modelBuilder.Entity<MaintenanceWork>(entity =>
            {
                entity.HasOne(maintenanceWork => maintenanceWork.Equipment)
                .WithMany(equipment => equipment.MaintenanceWorks)
                .HasForeignKey(maintenanceWork => maintenanceWork.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceWork-Problem M2O ***/

            modelBuilder.Entity<MaintenanceWork>(entity =>
            {
                entity.HasOne(maintenanceWork => maintenanceWork.Problem)
                .WithMany(problem => problem.MaintenanceWorks)
                .HasForeignKey(maintenanceWork => maintenanceWork.ProblemId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceWork-RenovationNeed M2O ***/

            modelBuilder.Entity<MaintenanceWork>(entity =>
            {
                entity.HasOne(maintenanceWork => maintenanceWork.RenovationNeed)
                .WithMany(renovationNeed => renovationNeed.MaintenanceWorks)
                .HasForeignKey(maintenanceWork => maintenanceWork.RenovationNeedId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            /*** MaintenanceWork-MaintenanceContact M2O ***/

            modelBuilder.Entity<MaintenanceWork>(entity =>
            {
                entity.HasOne(maintenanceWork => maintenanceWork.MaintenanceContact)
                .WithMany(maintenanceContact => maintenanceContact.MaintenanceWorks)
                .HasForeignKey(maintenanceWork => maintenanceWork.MaintenanceContactId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<DocumentS>();

            base.OnModelCreating(modelBuilder);
        }
    }
}