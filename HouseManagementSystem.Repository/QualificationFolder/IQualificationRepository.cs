using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.QualificationFolder
{
    public interface IQualificationRepository : IRepository<Qualification>
    {

        void addQualification(Qualification qualification);
        void deleteQualification(int id);
        void updateQualification(int id, string name, string description);
    }
}
