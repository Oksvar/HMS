using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.MaintenanceContactQualificationFolder;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using HouseManagementSystem.Repository.ProblemTypeQualificationFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.MaintananceContactFolder
{
    public class MaintenanceContactLogic : IMaintenanceContactLogic
    {
        IMaintenanceContactContactRepository repository;
        IQualificationRepository qualificationRepository;
        IMaintenanceContactQualificationRepository maintenancecontactQualification;
        IMaintenanceWorkRepository maintenanceworkRepository;
        IProblemTypeQualificationRepository problemTypeQualificationRepository;
        IMaintenanceContactQualificationRepository maintenancecontactQualificationRepository;
        public MaintenanceContactLogic(IMaintenanceContactContactRepository repository, IQualificationRepository qualificationRepository, IMaintenanceContactQualificationRepository MaintenanceContactQualification, IMaintenanceWorkRepository maintenanceworkRepository, IProblemTypeQualificationRepository problemTypeQualificationRepository, IMaintenanceContactQualificationRepository maintenancecontactQualificationRepository)
        {
            this.repository = repository;
            this.qualificationRepository = qualificationRepository;
            this.maintenancecontactQualification = MaintenanceContactQualification;
            this.maintenanceworkRepository = maintenanceworkRepository;
            this.problemTypeQualificationRepository = problemTypeQualificationRepository;
            this.maintenancecontactQualificationRepository = maintenancecontactQualificationRepository;
        }

        public void addMaintananceContact(MaintenanceContact maintananceContact)
        {
            repository.addMaintananceContact(maintananceContact);
        }

        public void assignQualificationToMaintenanceContact(int MCid, int Qid)
        {
            MaintenanceContactQualification maintenanceContactQualification = new MaintenanceContactQualification() { MaintenanceContactId = MCid, QualificationId = Qid };
            maintenancecontactQualification.addMaintenanceContactQualification(maintenanceContactQualification);
        }

        public void deleteMaintananceContact(int id)
        {
            repository.deleteMaintananceContact(id);
        }

        public MaintenanceContact getMaintananceContactById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<MaintenanceContact> getMaintananceContacts()
        {
            return repository.GetAll().ToList();
        }

        public IList<MaintenanceWork> GetMaintenanceWorks(int MCid)
        {
            return maintenanceworkRepository.GetAll().Where(x => x.MaintenanceContactId == MCid).ToList();
        }

        public async Task<IList<ContactCardDTO>> GetMaintenanceCardAsync(int problemTypeId)
        {
            var qualificationIds = problemTypeQualificationRepository.GetAll().Where(ptq => ptq.ProblemTypeId == problemTypeId)
                .Select(ptq => ptq.QualificationId).ToList();

            if (!qualificationIds.Any())
                return new List<ContactCardDTO>();

            var contactIds = maintenancecontactQualificationRepository.GetAll().Where(mcq => qualificationIds.Contains(mcq.QualificationId))
                .Select(mcq => mcq.MaintenanceContactId).Distinct().ToList();

            if (!contactIds.Any())
                return new List<ContactCardDTO>();

            var contacts = repository.GetAll().Where(mc => contactIds.Contains(mc.ContactId)).Select(mc => new ContactCardDTO
            {
                ContactId = mc.ContactId,
                Name = mc.Name,
                PhoneNumber = mc.Phone,
                Email = mc.Email,
                ContactQualification = string
                .Join(", ", mc.MaintenanceContactQualifications.Where(mcq => qualificationIds.Contains(mcq.QualificationId))
                .Select(mcq => mcq.Qualification.Name))
            })
            .ToList();

            return await Task.FromResult(contacts);
        }

        public IList<Qualification> MaintananceContactQulificcation(int MCid)
        {
            return maintenancecontactQualification.GetAll().Where(x => x.MaintenanceContactId == MCid).Select(ql => ql.Qualification).ToList();
        }

        public void removeQualificationFromMaintenanceContact(int MCQid)
        {
            maintenancecontactQualification.deleteMaintenanceContactQualification(MCQid);
        }

        public void updateMaintananceContact(int id, string name, string phone, string email, string comment)
        {
            repository.updateMaintananceContact(id, name, phone, email, comment);
        }

        public async Task<MaintenanceContactInfoDTO> GetMaintenanceInfoAsync(int id)
        {
        var contacts = repository.GetAll();
        var contact = contacts.Where(mc => mc.ContactId == id)
        .Select(mc => new MaintenanceContactInfoDTO
        {
            ContactId = mc.ContactId,
            Name = mc.Name,
            Phone = mc.Phone,
            Comment = mc.Comment,
            Email = mc.Email,

            Qualifications = mc.MaintenanceContactQualifications
                .Select(mcq => new Qualification
                {
                    QualificationId = mcq.Qualification.QualificationId,
                    Name = mcq.Qualification.Name,
                    Description = mcq.Qualification.Description
                }).ToList(),

            WorkHistory = mc.MaintenanceWorks.Select(w => new MaintenanceWorkDTO
            {
                WorkId = w.WorkId,
                ProblemId = w.ProblemId,
                ProblemTitle = w.Problem != null ? w.Problem.Title : string.Empty,
                RenovationNeedId = w.RenovationNeedId,
                RenovationName = w.RenovationNeed != null ? w.RenovationNeed.Name : string.Empty,
                ContactId = w.MaintenanceContactId,
                ContactName = w.MaintenanceContact != null ? w.MaintenanceContact.Name : string.Empty,
                EquipmentName = w.Equipment != null ? w.Equipment.Name : string.Empty,
                IsCompleted = w.Status,
                StartTime = w.StartDate,
                EndTime = w.EndDate
            }).ToList()
        })
        .FirstOrDefault();

            return await Task.FromResult(contact);
        }
    }
}
