using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FlatTenantFolder;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.FlatFolder
{
    public class FlatLogic : IFlatLogic
    {
        IFlatTenantRepository _FlatTenantRepository;
        IFlatRepository repository;
        IHouseRepository houseRepository;

        public FlatLogic(IFlatRepository repository, IFlatTenantRepository _FlatTenantRepository, IHouseRepository houseRepository)
        {
            this.repository = repository;
            this._FlatTenantRepository = _FlatTenantRepository;
            this.houseRepository = houseRepository;
        }
        public void addFlat(Flat flat)
        {
            repository.addFlat(flat);
        }

        public void addTenantToFlat(int flatId, int tenantId)
        {
            FlatTenant flatTenant = new FlatTenant() { FlatId = flatId, TenantId = tenantId };
            _FlatTenantRepository.addFlatTenant(flatTenant);
        }

        public void deleteFlat(int id)
        {
            repository.deleteFlat(id);
        }

        public Flat getFlatById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Flat> getFlats()
        {
            return repository.GetAll().ToList();
        }

        public IList<Tenant> GetTenantsofFlat(int flatId)
        {
            return _FlatTenantRepository.GetAll().Where(ft => ft.FlatId == flatId).Select(ft => ft.Tenant).ToList();
        }

        public void removeTenantFromFlat(int flatId, int tenantId)
        {
           FlatTenant? flatTenant = _FlatTenantRepository.GetAll().Where(ft => ft.FlatId == flatId && ft.TenantId == tenantId).FirstOrDefault();
           _FlatTenantRepository.deleteFlatTenant(flatTenant.FlatTenantId);
        }

        public void updateFlat(int id, int flatNumber, int size, int commonCost, bool isWaterMetric, bool isHeatingMetric, bool isGasMetric)
        {
            repository.updateFlat(id, flatNumber, size, commonCost, isWaterMetric, isHeatingMetric, isGasMetric);
        }

        //IList<House> IFlatLogic.GetAddressOfTheFlat(int flatId)
        //{
        //    return houseRepository.GetAll().Where(p => p.HouseId == flatId).ToList();

        //    //var house = houseRepository
        //    //    .GetAll()
        //    //    .FirstOrDefault(h => h.Flats.Any(f => f.FlatId == flatId));

        //    //return house?.Address ?? "Address not found";
        //}
    }
}
