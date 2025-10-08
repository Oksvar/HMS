using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.Qualifications
{
    public interface IQualificationService
    {
        List<Qualification> Qualifications { get; set; }
        Task GetQualifications();
        Task<Qualification> GetOneQualification(int id);
    }
}
