using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface ILecturerService
    {
        Task<LecturerDto> CreateAsync(LecturerDto lecturer);
        Task<List<LecturerDto>> GetAllAsync();
        Task<LecturerDto> GetByIdAsync(int id);
        Task<LecturerDto> GetByNameAsync(string name);
        Task<bool> UpdateAsync(LecturerDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
