using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class ResultService : IResultService
    {
        private readonly ICollegeRepository<Result> _resultRepo;
        private readonly ICollegeRepository<Students> _studentRepo;
        private readonly ICollegeRepository<Course> _courseRepo;
        private readonly IMapper _mapper;
        public ResultService(ICollegeRepository<Result> resultRepo,
        ICollegeRepository<Students> studentRepo,
         ICollegeRepository<Course> courseRepo,
          IMapper mapper)
        {
           _resultRepo = resultRepo;
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
        }
        public async Task<ResultReadDto> CreateAsync(ResultDto dto)
        {
            //validate score
            if(dto.Score < 0 || dto.Score > 100) 
            throw new Exception("Score must be between 0 and 100");

            //validate student 
            var student = await _studentRepo.GetAsync(c => c.Id == dto.StudentId);
            if (student == null)
                throw new Exception("student not found");

            //validate course
            var course = await _courseRepo.GetAsync(c => c.Id == dto.CourseId);
            if (course == null)
                throw new Exception("course not found");
            //prevent duplicate result

            var existing = await _resultRepo.GetAsync(c => c.StudentId == dto.StudentId
            && c.CourseId == dto.CourseId);

            if (existing != null)
                throw new Exception("Result already existing for this student and course");

            string grade = CalculateGrade(dto.Score);
            var result = new Result
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Score = dto.Score,
                Grade = grade
            };

            var created = await _resultRepo.CreateAsync(result);
            return _mapper.Map<ResultReadDto>(created);
        }

        private string CalculateGrade(decimal score)
        {
            if (score >= 70) return "A";
            if (score >= 60) return "B";
            if (score >= 50) return "C";
            if (score >= 45) return "D";
            if (score >= 40) return "E";
            return "F";
        }

        public async Task<List<ResultReadDto>> GetAllAsync()
        {
            var list = await _resultRepo.GetAllAsync();
            return _mapper.Map<List<ResultReadDto>>(list);
        }
    }
}
