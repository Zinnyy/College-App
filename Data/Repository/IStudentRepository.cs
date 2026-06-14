namespace College_App.Data.Repository
{
    public interface IStudentRepository : ICollegeRepository<Students>
    {
        Task<List<Students>> GetStudentByFeeStatus(int feeStatus);

    }
}
