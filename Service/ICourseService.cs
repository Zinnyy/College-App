using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface ICourseService
    {
        Task<CourseDto> CreateAsync (CourseDto dto);
        Task<List<CourseDto>> GetAllAsync ();
        Task<CourseDto> GetByIdAsync (int id);
        Task<CourseDto> GetByNameAsync (string name);
        Task<bool> UpdateAsync (CourseDto dto);
        Task<bool> DeleteAsync (int id);
    }
}
