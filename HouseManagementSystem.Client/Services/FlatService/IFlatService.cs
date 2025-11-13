using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.FlatService
{
    public interface IFlatService
    {
        List<Flat> Flats { get; set; }
        Task GetFlats();
        Task<Flat> GetOneFlat(int id);
        Task<bool> CreateFlat(Flat flat);
        Task UpdateeFlat(Flat flat);
        Task DeleteFlat(int id);
        Task<IList<House>> GetAdressOftheFlat(int id);
        Task<IList<Tenant>> GetTenantsOfFlat(int id);
        Task<bool> BulkFlats(List<Flat> flats);
    }
}
