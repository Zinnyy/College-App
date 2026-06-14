using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ICollegeRepository<Enrollment> _enrollRepo;
        private readonly ICollegeRepository<Students> _studentRepo;
        private readonly ICollegeRepository<Course> _courseRepo;
        private readonly IMapper _mapper;

        public EnrollmentService(ICollegeRepository<Enrollment> enrollRepo, ICollegeRepository<Students> studentRepo, ICollegeRepository<Course> courseRepo, IMapper mapper )
        {
            _enrollRepo = enrollRepo;
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
        }

        public async Task<EnrollmentDto> EnrollStudentAsync(EnrollmentDto dto)
        {
            var student = await _studentRepo.GetAsync(c => c.Id == dto.StudentId);
            if (student == null)
            {
                throw new Exception("Student does not Exist");
            }

            var course = await _courseRepo.GetAsync(c => c.Id == dto.CourseId);

            if (course == null)
                throw new Exception("Courser does not Exist");

            //prevent duplicate enrollment
            var existing = await _enrollRepo.GetAsync(c => c.StudentId == dto.StudentId
             && c.CourseId == dto.CourseId);

            if(existing != null)
            {
                throw new Exception("Student already enrolled in this course");
            }

            //create enrollment
            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrolledDate = DateTime.Now,
            };

            var result = await _enrollRepo.CreateAsync(enrollment);
            return _mapper.Map<EnrollmentDto>(result);
        }

        public async Task<List<EnrollmentReadDto>> GetAllAsync()
        {
            var list = await _enrollRepo.GetAllAsync();
            return _mapper.Map<List<EnrollmentReadDto>>(list);
        }
    }
}
