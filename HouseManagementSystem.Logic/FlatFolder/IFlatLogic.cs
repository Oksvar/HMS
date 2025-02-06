using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.FlatFolder
{
    public interface IFlatLogic
    {
        void addFlat(Flat flat);
        void deleteFlat(int id);
        IList<Tenant> GetTenantsofFlat(int flatid);
        void updateFlat(int id, int flatNumber, int size, int commonCost, bool isWaterMetric, bool isHeatingMetric, bool isGasMetric);
        Flat getFlatById(int id);
        IList<Flat> getFlats();
        void addTenantToFlat(int flatId, int tenantId);
        void removeTenantFromFlat(int flatId, int tenantId);

        //IList<House> GetAddressOfTheFlat(int flatId);
    }
}
