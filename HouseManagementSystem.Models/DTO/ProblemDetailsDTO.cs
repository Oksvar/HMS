namespace HouseManagementSystem.Models.DTO
{
    public class ProblemDetailsDTO
    {
        public Problem problem { get; set; }
        public House house { get; set; }
        public Tenant tenant { get; set; }
        public ProblemType problemType { get; set; }
        public Flat flat { get; set; }
    }
}
