using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.RepresentativeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RepresentativeFolder
{
    public class RepresentativeLogic : IRepresentativeLogic
    {
        IRepresentativeRepository repository;
        public RepresentativeLogic(IRepresentativeRepository repository)
        {
            this.repository = repository;
        }
        public void addRepresentative(Representative representative)
        {
            repository.addRepresentative(representative);
        }

        public void deleteRepresentative(int id)
        {
            repository.deleteRepresentative(id);
        }

        public Representative getRepresentativeById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Representative> getRepresentatives()
        {
            return repository.GetAll().ToList();
        }

        public void updateRepresentative(int id, string name, DateTime dateofbirth, string phone, string email, string Comment)
        {
            repository.updateRepresentative(id, name, dateofbirth, phone, email, Comment);
        }
    }
}
