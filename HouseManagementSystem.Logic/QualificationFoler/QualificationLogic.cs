using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.QualificationFolder
{
    public class QualificationLogic : IQualificationLogic
    {
        IQualificationRepository repository;
        public QualificationLogic(IQualificationRepository repository)
        {
            this.repository = repository;
        }
        public void addQualification(Qualification qualification)
        {
            repository.addQualification(qualification);
        }

        public void deleteQualification(int id)
        {
            repository.deleteQualification(id);
        }

        public Qualification getQualificationById(int id)
        {
            return  repository.GetOne(id);
        }

        public IList<Qualification> getQualifications()
        {
           return repository.GetAll().ToList();
        }

        public void updateQualification(int id, string name, string description)
        {
            repository.updateQualification(id, name, description);
        }
    }
}
