using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class ScheduleService : IScheduleService
    {
        private readonly ICollegeRepository<Schedule> _scheduRepo;
        private readonly ICollegeRepository<Lecturer> _lecturerRepo;
        private readonly ICollegeRepository<Course> _courseRepo;
        private readonly IMapper _mapper;

        public ScheduleService(ICollegeRepository<Schedule> scheduRepo, ICollegeRepository<Lecturer> lecturerRepo, ICollegeRepository<Course> courseRepo, IMapper mapper)
        {
            _scheduRepo = scheduRepo;
            _lecturerRepo = lecturerRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
        }

        public async Task<ScheduleReadDto> CreateAsync(ScheduleDto dto)
        {
            var course = await _courseRepo.GetAsync(c => c.Id == dto.CourseId);
            if (course == null) 

            throw new Exception("Course not found");

            var lecturer = await _lecturerRepo.GetAsync(c => c.Id == dto.LecturerId);
            if (lecturer == null)
                throw new Exception("Lecturer not found");

            //validate time
            if (dto.StartTime >= dto.EndTime)
                throw new Exception("Start time must be before end time");

            //prevent time clash
            var clash = await _scheduRepo.GetAsync(
                c => c.LecturerId == dto.LecturerId &&
                (
                dto.StartTime < c.EndTime &&
                dto.EndTime > c.StartTime
                ));

            if (clash != null)
                throw new Exception("Lectuer already has  a class at this time");

            var schedule = new Schedule
            {
                CourseId = dto.CourseId,
                LecturerId = dto.LecturerId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
            };

            var create = await _scheduRepo.CreateAsync(schedule);
            return _mapper.Map<ScheduleReadDto>(create);
        }

        public async Task<List<ScheduleReadDto>> GetAllAsync()
        {
            var list = await _scheduRepo.GetAllAsync();
            return _mapper.Map<List<ScheduleReadDto>>(list);
        }
    }
}
