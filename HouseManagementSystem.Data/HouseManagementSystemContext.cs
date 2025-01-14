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

            Tenant[] ownerTenants = new Tenant[]{
            /*Tenant ownertenant = */new Tenant() {tenantId = 1, Name="Petr Fadeev", DateOfBirth=Convert.ToDateTime("1999.06.15."), Email="asd.asd@dsa.ru", Phone=361111, Comment="Angry man" },//;
            /*Tenant ownertenant2 =*/ new Tenant() { tenantId = 2, Name = "Daniel Hagen", DateOfBirth = Convert.ToDateTime("2000.07.23."), Email = "dsa.dsa@asd.hu", Phone = 362222, Comment = "Cute boy" },//;
            //Tenant ownertenant21 = new Tenant() { tenantId = 21, Name = "John Smith", DateOfBirth = Convert.ToDateTime("1985.05.15."), Email = "john.smith@example.com", Phone = 361001, Comment = "Great neighbor" },//;
            //Tenant ownertenant22 = new Tenant() { tenantId = 22, Name = "Emily Johnson", DateOfBirth = Convert.ToDateTime("1990.07.23."), Email = "emily.johnson@example.com", Phone = 361002, Comment = "Friendly person" },//;
            /*Tenant ownerTenant3 = */new Tenant() { tenantId = 3, Name = "Michael Brown", DateOfBirth = Convert.ToDateTime("1975.03.12."), Email = "michael.brown@example.com", Phone = 361003, Comment = "Very helpful" },//;
            /*Tenant ownerTenant4 = */new Tenant() { tenantId = 4, Name = "Sarah Davis", DateOfBirth = Convert.ToDateTime("1988.09.01."), Email = "sarah.davis@example.com", Phone = 361004, Comment = "Enjoys gardening" },//;
            /*Tenant ownerTenant5 = */new Tenant() { tenantId = 5, Name = "David Wilson", DateOfBirth = Convert.ToDateTime("1995.01.21."), Email = "david.wilson@example.com", Phone = 361005, Comment = "Quiet and respectful" },//;
            /*Tenant ownerTenant6 = */new Tenant() { tenantId = 6, Name = "Laura Martinez", DateOfBirth = Convert.ToDateTime("2000.02.10."), Email = "laura.martinez@example.com", Phone = 361006, Comment = "Loves cooking" },//;
            /*Tenant ownerTenant7 = */new Tenant() { tenantId = 7, Name = "James Garcia", DateOfBirth = Convert.ToDateTime("1992.06.18."), Email = "james.garcia@example.com", Phone = 361007, Comment = "Very organized" },//;
            /*Tenant ownerTenant8 = */new Tenant() { tenantId = 8, Name = "Olivia Miller", DateOfBirth = Convert.ToDateTime("1983.12.25."), Email = "olivia.miller@example.com", Phone = 361008, Comment = "Cheerful personality" },//;
            /*Tenant ownerTenant9 = */new Tenant() { tenantId = 9, Name = "Robert White", DateOfBirth = Convert.ToDateTime("1978.04.14."), Email = "robert.white@example.com", Phone = 361009, Comment = "Tech-savvy" },//;
            /*Tenant ownerTenant10 =*/ new Tenant() { tenantId = 10, Name = "Sophia Harris", DateOfBirth = Convert.ToDateTime("1999.11.30."), Email = "sophia.harris@example.com", Phone = 361010, Comment = "Kind-hearted" },//;
            /*Tenant ownerTenant11 =*/ new Tenant() { tenantId = 11, Name = "William Clark", DateOfBirth = Convert.ToDateTime("1987.08.17."), Email = "william.clark@example.com", Phone = 361011, Comment = "Plays guitar" },//;
            /*Tenant ownerTenant12 =*/ new Tenant() { tenantId = 12, Name = "Elizabeth Rodriguez", DateOfBirth = Convert.ToDateTime("1993.03.02."), Email = "elizabeth.rodriguez@example.com", Phone = 361012, Comment = "Dog lover" },//;
            /*Tenant ownerTenant13 =*/ new Tenant() { tenantId = 13, Name = "Christopher Lewis", DateOfBirth = Convert.ToDateTime("1970.09.05."), Email = "christopher.lewis@example.com", Phone = 361013, Comment = "Likes woodworking" },//;
            /*Tenant ownerTenant14 =*/ new Tenant() { tenantId = 14, Name = "Isabella Lee", DateOfBirth = Convert.ToDateTime("1998.10.15."), Email = "isabella.lee@example.com", Phone = 361014, Comment = "Good with kids" },//;
            /*Tenant ownerTenant15 =*/ new Tenant() { tenantId = 15, Name = "Matthew Walker", DateOfBirth = Convert.ToDateTime("1982.07.12."), Email = "matthew.walker@example.com", Phone = 361015, Comment = "Very tidy" },//;
            /*Tenant ownerTenant16 =*/ new Tenant() { tenantId = 16, Name = "Emma Hall", DateOfBirth = Convert.ToDateTime("2001.04.08."), Email = "emma.hall@example.com", Phone = 361016, Comment = "Book enthusiast" },//;
            /*Tenant ownerTenant17 =*/ new Tenant() { tenantId = 17, Name = "Andrew Allen", DateOfBirth = Convert.ToDateTime("1980.05.06."), Email = "andrew.allen@example.com", Phone = 361017, Comment = "Fitness enthusiast" },//;
            /*Tenant ownerTenant18 =*/ new Tenant() { tenantId = 18, Name = "Mia Young", DateOfBirth = Convert.ToDateTime("1997.08.22."), Email = "mia.young@example.com", Phone = 361018, Comment = "Creative thinker" },//;
            /*Tenant ownerTenant19 =*/ new Tenant() { tenantId = 19, Name = "Joshua King", DateOfBirth = Convert.ToDateTime("1984.01.20."), Email = "joshua.king@example.com", Phone = 361019, Comment = "Coffee lover" },//;
            /*Tenant ownerTenant20 =*/ new Tenant() { tenantId = 20, Name = "Ava Scott", DateOfBirth = Convert.ToDateTime("1996.09.19."), Email = "ava.scott@example.com", Phone = 361020, Comment = "Bakes amazing pies" }};

            Keeper keeper = new Keeper() { KeeeperId = 1, Name = "Csaba Magyar", DateOfBirth = Convert.ToDateTime("1965.06.25."), Email = "dsa.dsa@asd.com", Phone = 361111, Comment = "Bad keeper" };
            Keeper keeper3 = new Keeper() { KeeeperId = 3, Name = "Koty Kalaloty", DateOfBirth = Convert.ToDateTime("1962.06.25."), Email = "dsa.dsa@asd.com", Phone = 363333, Comment = "Just keeper" };
            Keeper keeper2 = new Keeper() { KeeeperId = 2, Name = "Janos Kiss", DateOfBirth = Convert.ToDateTime("1975.07.05."), Email = "dsafdsdsa@dsaafds.com", Phone = 362222, Comment = "Good keeper" };

            Representative representative = new Representative() { RepresentativeId = 1, Name = "Képviselő János", DateOfBirth = Convert.ToDateTime("2006.07.25."), Email = "good.rep@asd.com", Phone = 361111, Comment = "Good representative" };
            Representative representative2 = new Representative() { RepresentativeId = 2, Name = "Képviselő János", DateOfBirth = Convert.ToDateTime("2006.07.25."), Email = "bad.rep@asd.com", Phone = 361111, Comment = "Bad representative" };

            House house = new House() { HouseId = 1, Address = "1076 Budapest, Thököly út 17.", HRSZ = "32855" };
            House house2 = new House() { HouseId = 2, Address = "1061 Budapest, Káldy Gyula utca 1.", HRSZ = "29279" };


            Floor[] floors = new Floor[]{
            /*Floor floor = */new Floor() { FloorId = 1, HouseId = 1, Staircase = "A", FloorNumber = 0 },//;
            /*Floor floor1 =*/ new Floor() { FloorId = 2, HouseId = 1, Staircase = "A", FloorNumber = 1 },//;
            /*Floor floor2 =*/ new Floor() { FloorId = 3, HouseId = 1, Staircase = "A", FloorNumber = 2 },//;
            /*Floor floor3 =*/ new Floor() { FloorId = 4, HouseId = 1, Staircase = "A", FloorNumber = 3 },//;
            /*Floor floor4 =*/ new Floor() { FloorId = 5, HouseId = 1, Staircase = "A", FloorNumber = 4 },//;
            /*              */
            /*Floor floor5 =*/ new Floor() { FloorId = 6, HouseId = 2, Staircase = "A", FloorNumber = 0 },//;
            /*Floor floor6 =*/ new Floor() { FloorId = 7, HouseId = 2, Staircase = "A", FloorNumber = 1 },//;
            /*Floor floor7 =*/ new Floor() { FloorId = 8, HouseId = 2, Staircase = "A", FloorNumber = 2 },//;
            /*Floor floor8 =*/ new Floor() { FloorId = 9, HouseId = 2, Staircase = "A", FloorNumber = 3 },//;
            /*Floor floor9 =*/ new Floor() { FloorId = 10, HouseId = 2, Staircase = "A", FloorNumber = 4 } };

            Flat[] flats = new Flat[]{
            /*Flat flat = */new Flat() { FlatId = 1, HouseId = 1, FloorId = 1, FlatNo = 1, OwnerId = 1, Size = 76, CommonCost = 8700, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat1 =*/ new Flat() { FlatId = 2, HouseId = 1, FloorId = 1, FlatNo = 2, OwnerId = 2, Size = 36, CommonCost = 14760, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat2 =*/ new Flat() { FlatId = 3, HouseId = 1, FloorId = 2, FlatNo = 3, OwnerId = 3, Size =  56, CommonCost = 12750, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat4 =*/ new Flat() { FlatId = 4, HouseId = 1, FloorId = 2, FlatNo = 4, OwnerId = 4, Size = 42, CommonCost = 8900, IsWaterMetric = true, IsGasMetric = false, IsHeatingMetric = true },//;
            /*Flat flat5 =*/ new Flat() { FlatId = 5, HouseId = 1, FloorId = 3, FlatNo = 5, OwnerId = 5, Size = 78, CommonCost = 9800, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat6 =*/ new Flat() { FlatId = 6, HouseId = 1, FloorId = 3, FlatNo = 6, OwnerId = 6, Size = 67, CommonCost = 12000, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat7 =*/ new Flat() { FlatId = 7, HouseId = 1, FloorId = 4, FlatNo = 7, OwnerId = 7, Size = 54, CommonCost = 7600, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat8 =*/ new Flat() { FlatId = 8, HouseId = 1, FloorId = 4, FlatNo = 8, OwnerId = 8, Size = 88, CommonCost = 13400, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat9 =*/ new Flat() { FlatId = 9, HouseId = 1, FloorId = 5, FlatNo = 9, OwnerId = 9, Size = 59, CommonCost = 10400, IsWaterMetric = true, IsGasMetric = false, IsHeatingMetric = false },//;
            /*Flat flat10 =*/ new Flat() { FlatId = 10, HouseId = 1, FloorId = 5, FlatNo = 10, OwnerId = 10, Size = 60, CommonCost = 9100, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = true },//;

            /*Flat flat11 = */new Flat() { FlatId = 11, HouseId = 2, FloorId = 6, FlatNo = 1, OwnerId = 11, Size = 50, CommonCost = 8200, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat12 = */new Flat() { FlatId = 12, HouseId = 2, FloorId = 6, FlatNo = 2, OwnerId = 12, Size = 45, CommonCost = 9100, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat13 = */new Flat() { FlatId = 13, HouseId = 2, FloorId = 7, FlatNo = 3, OwnerId = 13, Size = 68, CommonCost = 12400, IsWaterMetric = true, IsGasMetric = false, IsHeatingMetric = false },//;
            /*Flat flat14 = */new Flat() { FlatId = 14, HouseId = 2, FloorId = 7, FlatNo = 4, OwnerId = 14, Size = 73, CommonCost = 13200, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat15 = */new Flat() { FlatId = 15, HouseId = 2, FloorId = 8, FlatNo = 5, OwnerId = 15, Size = 48, CommonCost = 8600, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat16 = */new Flat() { FlatId = 16, HouseId = 2, FloorId = 8, FlatNo = 6, OwnerId = 16, Size = 62, CommonCost = 11000, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat17 = */new Flat() { FlatId = 17, HouseId = 2, FloorId = 9, FlatNo = 7, OwnerId = 17, Size = 55, CommonCost = 8900, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = false },//;
            /*Flat flat18 = */new Flat() { FlatId = 18, HouseId = 2, FloorId = 9, FlatNo = 8, OwnerId = 18, Size = 75, CommonCost = 13700, IsWaterMetric = true, IsGasMetric = true, IsHeatingMetric = true },//;
            /*Flat flat19 = */new Flat() { FlatId = 19, HouseId = 2, FloorId = 10, FlatNo = 9, OwnerId = 19, Size = 53, CommonCost = 9700, IsWaterMetric = true, IsGasMetric = false, IsHeatingMetric = false },//;
            /*Flat flat20 = */new Flat() { FlatId = 20, HouseId = 2, FloorId = 10, FlatNo = 10, OwnerId = 20, Size = 60, CommonCost = 11200, IsWaterMetric = false, IsGasMetric = true, IsHeatingMetric = true } };

            Tenant[] tenantTenants = new Tenant[]{
            /*Tenant tenant21 = */new Tenant() { tenantId = 21, Name = "Lucas Carter", DateOfBirth = Convert.ToDateTime("1989.11.11."), Email = "lucas.carter@example.com", Phone = 361021, Comment = "Great storyteller" },//;
            /*Tenant tenant22 = */new Tenant() { tenantId = 22, Name = "Charlotte Ramirez", DateOfBirth = Convert.ToDateTime("1992.03.23."), Email = "charlotte.ramirez@example.com", Phone = 361022, Comment = "Passionate about art" },//;
            /*Tenant tenant23 = */new Tenant() { tenantId = 23, Name = "Ethan Robinson", DateOfBirth = Convert.ToDateTime("1976.12.07."), Email = "ethan.robinson@example.com", Phone = 361023, Comment = "Enjoys hiking" },//;
            /*Tenant tenant24 = */new Tenant() { tenantId = 24, Name = "Amelia Perez", DateOfBirth = Convert.ToDateTime("1981.10.01."), Email = "amelia.perez@example.com", Phone = 361024, Comment = "Always smiling" },//;
            /*Tenant tenant25 = */new Tenant() { tenantId = 25, Name = "Liam Martinez", DateOfBirth = Convert.ToDateTime("1990.02.15."), Email = "liam.martinez@example.com", Phone = 361025, Comment = "Avid reader" },//;
            /*Tenant tenant26 = */new Tenant() { tenantId = 26, Name = "Sophia Taylor", DateOfBirth = Convert.ToDateTime("1995.06.18."), Email = "sophia.taylor@example.com", Phone = 361026, Comment = "Gardening enthusiast" },//;
            /*Tenant tenant27 = */new Tenant() { tenantId = 27, Name = "Benjamin Harris", DateOfBirth = Convert.ToDateTime("1983.07.14."), Email = "benjamin.harris@example.com", Phone = 361027, Comment = "Tech enthusiast" },//;
            /*Tenant tenant28 = */new Tenant() { tenantId = 28, Name = "Emily Clark", DateOfBirth = Convert.ToDateTime("1987.04.20."), Email = "emily.clark@example.com", Phone = 361028, Comment = "Friendly and approachable" },//;
            /*Tenant tenant29 = */new Tenant() { tenantId = 29, Name = "Henry Walker", DateOfBirth = Convert.ToDateTime("1979.09.09."), Email = "henry.walker@example.com", Phone = 361029, Comment = "Loves fishing" },//;
            /*Tenant tenant30 = */new Tenant() { tenantId = 30, Name = "Lily Lewis", DateOfBirth = Convert.ToDateTime("1998.11.25."), Email = "lily.lewis@example.com", Phone = 361030, Comment = "Photography hobbyist" },//;
            /*Tenant tenant31 = */new Tenant() { tenantId = 31, Name = "Mason Hall", DateOfBirth = Convert.ToDateTime("1985.05.29."), Email = "mason.hall@example.com", Phone = 361031, Comment = "Fitness freak" },//;
            /*Tenant tenant32 = */new Tenant() { tenantId = 32, Name = "Ella Scott", DateOfBirth = Convert.ToDateTime("1993.03.17."), Email = "ella.scott@example.com", Phone = 361032, Comment = "Amazing cook" },//;
            /*Tenant tenant33 = */new Tenant() { tenantId = 33, Name = "James Lee", DateOfBirth = Convert.ToDateTime("1977.06.13."), Email = "james.lee@example.com", Phone = 361033, Comment = "Sports fan" },//;
            /*Tenant tenant34 = */new Tenant() { tenantId = 34, Name = "Grace Turner", DateOfBirth = Convert.ToDateTime("1982.08.19."), Email = "grace.turner@example.com", Phone = 361034, Comment = "Animal lover" },//;
            /*Tenant tenant35 = */new Tenant() { tenantId = 35, Name = "Alexander Young", DateOfBirth = Convert.ToDateTime("1991.01.11."), Email = "alexander.young@example.com", Phone = 361035, Comment = "Enjoys traveling" },//;
            /*Tenant tenant36 = */new Tenant() { tenantId = 36, Name = "Chloe Gonzalez", DateOfBirth = Convert.ToDateTime("1997.12.03."), Email = "chloe.gonzalez@example.com", Phone = 361036, Comment = "Passionate writer" },//;
            /*Tenant tenant37 = */new Tenant() { tenantId = 37, Name = "Jack Nelson", DateOfBirth = Convert.ToDateTime("1988.03.27."), Email = "jack.nelson@example.com", Phone = 361037, Comment = "History buff" },//;
            /*Tenant tenant38 = */new Tenant() { tenantId = 38, Name = "Zoe Ramirez", DateOfBirth = Convert.ToDateTime("2000.07.05."), Email = "zoe.ramirez@example.com", Phone = 361038, Comment = "Movie fanatic" },//;
            /*Tenant tenant39 = */new Tenant() { tenantId = 39, Name = "Oliver Carter", DateOfBirth = Convert.ToDateTime("1974.11.18."), Email = "oliver.carter@example.com", Phone = 361039, Comment = "Chess player" },//;
            /*Tenant tenant40 = */new Tenant() { tenantId = 40, Name = "Mia Evans", DateOfBirth = Convert.ToDateTime("1999.09.30."), Email = "mia.evans@example.com", Phone = 361040, Comment = "Friendly neighbor" } };


            FlatTenant[] flatTenants = new FlatTenant[]{
            /*FlatTenant flatTenant = */new FlatTenant() { FlatTenantId = 1, FlatId = 1, TenantId = 21 },//;
            /*FlatTenant flatTenant2 =*/ new FlatTenant() { FlatTenantId = 2, FlatId = 2, TenantId = 22 },//;
            /*FlatTenant flatTenant3 =*/ new FlatTenant() { FlatTenantId = 3, FlatId = 3, TenantId = 23 },//;
            /*FlatTenant flatTenant4 =*/ new FlatTenant() { FlatTenantId = 4, FlatId = 4, TenantId = 24 },//;
            /*FlatTenant flatTenant5 =*/ new FlatTenant() { FlatTenantId = 5, FlatId = 5, TenantId = 25 },//;
            /*FlatTenant flatTenant6 =*/ new FlatTenant() { FlatTenantId = 6, FlatId = 6, TenantId = 26 },//;
            /*FlatTenant flatTenant7 =*/ new FlatTenant() { FlatTenantId = 7, FlatId = 6, TenantId = 27 },//; // Second tenant for Flat 6
            /*FlatTenant flatTenant8 =*/ new FlatTenant() { FlatTenantId = 8, FlatId = 8, TenantId = 28 },//;
            /*FlatTenant flatTenant9 =*/ new FlatTenant() { FlatTenantId = 9, FlatId = 9, TenantId = 29 },//;
            /*FlatTenant flatTenant10 =*/ new FlatTenant() { FlatTenantId = 10, FlatId = 10, TenantId = 30 },//;
            /*FlatTenant flatTenant11 =*/ new FlatTenant() { FlatTenantId = 11, FlatId = 10, TenantId = 31 },//; // Second tenant for Flat 10
            /*FlatTenant flatTenant12 =*/ new FlatTenant() { FlatTenantId = 12, FlatId = 10, TenantId = 32 },//; // Third tenant for Flat 10
            /*FlatTenant flatTenant13 =*/ new FlatTenant() { FlatTenantId = 13, FlatId = 13, TenantId = 33 },//;
            /*FlatTenant flatTenant14 =*/ new FlatTenant() { FlatTenantId = 14, FlatId = 14, TenantId = 34 },//;
            /*FlatTenant flatTenant15 =*/ new FlatTenant() { FlatTenantId = 15, FlatId = 15, TenantId = 35 },//;
            /*FlatTenant flatTenant16 =*/ new FlatTenant() { FlatTenantId = 16, FlatId = 16, TenantId = 36 },//;
            /*FlatTenant flatTenant17 =*/ new FlatTenant() { FlatTenantId = 17, FlatId = 18, TenantId = 37 },//;
            /*FlatTenant flatTenant18 =*/ new FlatTenant() { FlatTenantId = 18, FlatId = 18, TenantId = 38 },//;
            /*FlatTenant flatTenant19 =*/ new FlatTenant() { FlatTenantId = 19, FlatId = 19, TenantId = 39 },//;
            /*FlatTenant flatTenant20 =*/ new FlatTenant() { FlatTenantId = 20, FlatId = 20, TenantId = 40 } };

            HouseKeeper houseKeeper = new HouseKeeper() { HouseKeeperId = 1, HouseId = 1, KeeperId = 1 };
            HouseKeeper houseKeeper2 = new HouseKeeper() { HouseKeeperId = 2, HouseId = 1, KeeperId = 3 };
            HouseKeeper houseKeeper3 = new HouseKeeper() { HouseKeeperId = 3, HouseId = 2, KeeperId = 2 };

            HouseRepresentative houseRepresentative = new HouseRepresentative() { HouseRepId = 1, HouseId = 1, RepresentativeId = 1 };
            HouseRepresentative houseRepresentative2 = new HouseRepresentative() { HouseRepId = 2, HouseId = 2, RepresentativeId = 2 };

            Equipment houseEquipment = new Equipment() { EquipmentId = 1, HouseId = 1, Name = "Elevator", Description = "Good Elevator", SerialNumber = "Elevator1", MaintenancePeriodInDays = 365, LastChecked = Convert.ToDateTime("2024.02.07.") };
            Equipment houseEquipment2 = new Equipment() { EquipmentId = 2, HouseId = 2, Name = "Elevator", Description = "Bad Elevator", SerialNumber = "Elevator2", MaintenancePeriodInDays = 182, LastChecked = Convert.ToDateTime("2024.02.09.") };

            Equipment floorEquipment = new Equipment() { EquipmentId = 3, FloorId=1, Name = "Mat", Description = "Good Mat", SerialNumber = "Mat1", MaintenancePeriodInDays = 10, LastChecked = Convert.ToDateTime("2024.01.07.") };
            Equipment floorEquipment2 = new Equipment() { EquipmentId = 4, FloorId=1, Name = "Fire Extungisher", Description = "Extungish fire", SerialNumber = "FireExtungisher1", MaintenancePeriodInDays = 30, LastChecked = Convert.ToDateTime("2024.04.10.") };

            RenovationNeed renovationNeed = new RenovationNeed() { RenovationNeedId = 1, HouseId=1, Cost = 500000, DeadLine = Convert.ToDateTime("2026.10.07."), Description="Door is broken", Name="Door renovation", Priority=3 };
            RenovationNeed renovationNeed2 = new RenovationNeed() { RenovationNeedId = 2, HouseId = 2, Cost = 9000000, DeadLine = Convert.ToDateTime("2025.04.30."), Description = "Stair is collapsing", Name = "Stair renovation", Priority = 1 };

            //Need to create Connections here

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

            modelBuilder.Entity<Tenant>().HasData(/*ownerTenants, */tenantTenants);
            modelBuilder.Entity<Keeper>().HasData(keeper, keeper2, keeper3);
            modelBuilder.Entity<Representative>().HasData(representative, representative2);
            modelBuilder.Entity<House>().HasData(house, house2);
            modelBuilder.Entity<Floor>().HasData(floors);
            modelBuilder.Entity<Flat>().HasData(flats);
            modelBuilder.Entity<FlatTenant>().HasData(flatTenants);
            modelBuilder.Entity<HouseKeeper>().HasData(houseKeeper, houseKeeper2, houseKeeper3);
            modelBuilder.Entity<HouseRepresentative>().HasData(houseRepresentative, houseRepresentative2);
            //modelBuilder.Entity<Equipment>().HasData(houseEquipment, houseEquipment2, floorEquipment, floorEquipment2);
            modelBuilder.Entity<RenovationNeed>().HasData(renovationNeed, renovationNeed2);

            base.OnModelCreating(modelBuilder);
        }
    }
}