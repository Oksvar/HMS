using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RepresentativeFolder
{
    public interface IRepresentativeLogic
    {
        void addRepresentative(Representative representative);
        void deleteRepresentative(int id);
        void updateRepresentative(int id, string name, DateTime dateofbirth, string phone, string email, string Comment);
        Representative getRepresentativeById(int id);
        IList<Representative> getRepresentatives();

    }
}
