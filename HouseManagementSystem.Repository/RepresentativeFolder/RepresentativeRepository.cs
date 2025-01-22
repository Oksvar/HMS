using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RepresentativeFolder
{
    public class RepresentativeRepository : Repository<Representative>, IRepresentativeRepository
    {
        public RepresentativeRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addRepresentative(Representative representative)
        {
            dBContextManagement.Representatives.Add(representative);
            dBContextManagement.SaveChanges();
        }

        public void deleteRepresentative(int id)
        {
            dBContextManagement.Representatives.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Representative GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.RepresentativeId == id);
        }

        public void updateRepresentative(int id, string name, DateTime dateofbirth, string phone, string email, string Comment)
        {
            var representative = GetOne(id);
            representative.Name = name;
            representative.DateOfBirth = dateofbirth;
            representative.Phone = phone;
            representative.Email = email;
            representative.Comment = Comment;
            dBContextManagement.SaveChanges();
        }
    }
}
