using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface IResultService
    {
        Task<ResultReadDto> CreateAsync(ResultDto dto);
        Task<List<ResultReadDto>> GetAllAsync();
    }
}
