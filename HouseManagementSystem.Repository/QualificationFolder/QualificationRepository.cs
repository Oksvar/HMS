using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.QualificationFolder
{
    public class QualificationRepository : Repository<Qualification>, IQualificationRepository
    {
        public QualificationRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addQualification(Qualification qualification)
        {
            dBContextManagement.Qualifications.Add(qualification);
            dBContextManagement.SaveChanges();
        }

        public void deleteQualification(int id)
        {
            dBContextManagement.Qualifications.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Qualification GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.QualificationId == id);
        }

        public void updateQualification(int id, string name, string description)
        {
            var qualification = GetOne(id);
            qualification.Name = name;
            qualification.Description = description;
            dBContextManagement.SaveChanges();
        }
    }
}
