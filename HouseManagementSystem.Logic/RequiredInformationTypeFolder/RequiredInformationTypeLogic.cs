using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.RequiredInformationTypeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RequiredInformationTypeFolder
{
    internal class RequiredInformationTypeLogic : IRequiredInformationTypeLogic
    {
        IRequiredInformationTypeRepository repository;
        public RequiredInformationTypeLogic(IRequiredInformationTypeRepository repository)
        {
            this.repository = repository;
        }
        public void addRequiredInformationType(RequiredInformationType requiredInformationType)
        {
            repository.addRequiredInformationType(requiredInformationType);
        }

        public void deleteRequiredInformationType(int id)
        {
            repository.deleteRequiredInformationType(id);
        }

        public RequiredInformationType getRequiredInformationTypeById(int id)
        {
           return repository.GetOne(id);
        }

        public IList<RequiredInformationType> getRequiredInformationTypes()
        {
            return  repository.GetAll().ToList();
        }

        public void updateRequiredInformationType(int id, string name, string value)
        {
            repository.updateRequiredInformationType(id, name, value);
        }
    }
}
