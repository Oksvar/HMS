using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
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
        IFlatRepository repository;

        public FlatLogic(IFlatRepository repository)
        {
            this.repository = repository;
        }
        public void addFlat(Flat flat)
        {
            repository.addFlat(flat);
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

        public void updateFlat(int id, int flatNumber, string staircase, int size, int commonCost, bool isWaterMetric, bool isHeatingMetric, bool isGasMetric)
        {
            repository.updateFlat(id, flatNumber, staircase, size, commonCost, isWaterMetric, isHeatingMetric, isGasMetric);
        }
    }
}
