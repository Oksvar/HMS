using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.EquipmentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FlatFolder
{
    public class FlatRepository : Repository<Flat>, IFlatRepository
    {
        public FlatRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addFlat(Flat flat)
        {
            dBContextManagement.Flats.Add(flat);
            dBContextManagement.SaveChanges();
        }

        public void deleteFlat(int id)
        {
            dBContextManagement.Flats.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Flat GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.FlatId == id);
        }

        public void updateFlat(int id, int flatNumber, string staircase, int size, int commonCost, bool isWaterMetric, bool isHeatingMetric, bool isGasMetric)
        {
            var flat = GetOne(id);
            flat.FlatNo = flatNumber;
            flat.Staircase = staircase;
            flat.Size = size;
            flat.CommanCost = commonCost;
            flat.IsWaterMetric = isWaterMetric;
            flat.IsGasMetric = isGasMetric;
            flat.IsHeatingMetric = isHeatingMetric;
            dBContextManagement.SaveChanges();
        }
    }
}
