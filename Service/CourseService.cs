using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class CourseService : ICourseService
    {
        private readonly ICollegeRepository<Course> _courseRepo;
        private readonly ICollegeRepository<Department> _departmentRepo;
        private readonly IMapper _mapper;

        public CourseService(ICollegeRepository<Course> courseRepo, ICollegeRepository<Department> departmentRepo, IMapper mapper)
        {
            _courseRepo = courseRepo;
            _departmentRepo = departmentRepo;
            _mapper = mapper;
        }
        public async Task<CourseDto> CreateAsync(CourseDto dto)
        {
            var dept = await _departmentRepo.GetAsync(c => c.Id == dto.DepartmentId);
            if (dept == null)
            throw new Exception("Department does not Exist");

            //prevent duplicate course code
            var existing = await _courseRepo.GetAsync(c => c.CourseCode == dto.CourseCode);
            if (existing != null)
                throw new Exception("Course code already exist");

            var course = _mapper.Map<Course>(dto);

            course.ModifiedDate = DateTime.Now;
            course.CreatedDate = DateTime.Now;
            course.IsDeleted = false;
            course.IsActive = true;

            var result = await _courseRepo.CreateAsync(course);
            return _mapper.Map<CourseDto>(result);
        }


        public async Task<List<CourseDto>> GetAllAsync()
        {
            var courses = await _courseRepo.GetAllByFilterAsync(c => !c.IsDeleted);
            return _mapper.Map<List<CourseDto>>(courses);
        }

        public async Task<CourseDto> GetByIdAsync(int id)
        {
            var course = await _courseRepo.GetAsync(c => c.Id == id && !c.IsDeleted);
            if (course == null)
            throw new Exception($"Course with id: {id} is not found");

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto> GetByNameAsync(string name)
        {
            var course = await _courseRepo.GetAsync(c => c.CourseName == name && !c.IsDeleted);
            if (course == null)
                throw new Exception($"Course with name: {name} is not found");

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<bool> UpdateAsync(CourseDto dto)
        {
            var existing = await _courseRepo.GetAsync(c => c.Id == dto.Id, true);
            if (existing == null)
                throw new Exception($"Course  is not found");

            _mapper.Map(dto, existing);
            existing.ModifiedDate = DateTime.Now;

            await _courseRepo.UpdateAsync(existing);
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _courseRepo.GetAsync(c => c.Id == id );
            if (course == null)
                throw new Exception($"Course with id: {id} is not found");
            course.IsDeleted = true;
            await _courseRepo.UpdateAsync(course);
            return true;

        }
    }
}
