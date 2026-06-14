using College_App.Data;
using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface IScheduleService
    {
        Task<ScheduleReadDto> CreateAsync(ScheduleDto dto);
        Task<List<ScheduleReadDto>> GetAllAsync();
    }
}
