using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class LecturerService : ILecturerService
    {
        private readonly ICollegeRepository<Lecturer> _lectureRepo;
        private readonly ICollegeRepository<Department> _deptRepo;
        private readonly IMapper _mapper;

        public LecturerService(ICollegeRepository<Lecturer> lectureRepo, ICollegeRepository<Department> deptRepo, IMapper mapper)
        {
            _lectureRepo = lectureRepo;
            _deptRepo = deptRepo;
            _mapper = mapper;
        }
        public async Task<LecturerDto> CreateAsync(LecturerDto dto)
        {
            var existing = await _lectureRepo.GetAsync(c => c.Email == dto.Email);
            if (existing != null)
                throw new Exception("Lectuere email already exists");

            var dept = await _deptRepo.GetAsync(c => c.Id == dto.DepartmentId);
            if (dept == null) throw new Exception("Department does not exist");

            var lecturer = _mapper.Map<Lecturer>(dto);
            lecturer.CreatedDate = DateTime.Now;
            lecturer.ModifiedDate = DateTime.Now;
            lecturer.IsDeleted = false;
            lecturer.IsActive = true;

            var result = await _lectureRepo.CreateAsync(lecturer);
            return _mapper.Map<LecturerDto>(result);
        }

       

        public async Task<List<LecturerDto>> GetAllAsync()
        {
            var lecturers = await _lectureRepo.GetAllAsync();
            return _mapper.Map<List<LecturerDto>>(lecturers);
        }

        public async Task<LecturerDto> GetByIdAsync(int id)
        {
            var lecturer = await _lectureRepo.GetAsync(c => c.Id == id);
            if (lecturer == null)
                throw new Exception("Lecturer does not exist");

            return _mapper.Map<LecturerDto>(lecturer);
        }

        public async Task<LecturerDto> GetByNameAsync(string name)
        {
            var lecturer = await _lectureRepo.GetAsync(c => c.Name == name);
            if (lecturer == null)
                throw new Exception("Lecturer does not exist");

            return _mapper.Map<LecturerDto>(lecturer);
        }

        public async Task<bool> UpdateAsync(LecturerDto dto)
        {
            var lecturer = await _lectureRepo.GetAsync(c => c.Id == dto.Id);
            if (lecturer == null)
                throw new Exception("Lecturer does not exist");

            _mapper.Map(dto, lecturer);
            lecturer.ModifiedDate = DateTime.Now;

            await _lectureRepo.UpdateAsync(lecturer);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lecturer = await _lectureRepo.GetAsync(c => c.Id == id);
            if (lecturer == null)
                throw new Exception("Lecturer does not exist");
            
            lecturer.IsDeleted = true;
            await _lectureRepo.UpdateAsync(lecturer);
            return true;
        }
    }
}
