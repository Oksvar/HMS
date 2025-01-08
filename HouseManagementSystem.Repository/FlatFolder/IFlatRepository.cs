using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FlatFolder
{
    public interface IFlatRepository : IRepository<Flat>
    {
        void addFlat(Flat flat);
        void deleteFlat(int id);
        void updateFlat(int id, int flatNumber, string staircase, int size, int commonCost, bool isWaterMetric, bool isHeatingMetric, bool isGasMetric);
    }
}
