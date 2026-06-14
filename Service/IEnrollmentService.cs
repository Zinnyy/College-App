using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollStudentAsync(EnrollmentDto dto);
        Task<List<EnrollmentReadDto>> GetAllAsync();
    }
}
