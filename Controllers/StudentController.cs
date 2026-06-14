using AutoMapper;
using AutoMapper.QueryableExtensions;
using College_App.Data;
using College_App.Data.DbContexts;
using College_App.Data.Repository;
using College_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors(PolicyName = "AllowOnlyLocalHost")]
    //[Authorize(AuthenticationSchemes = "JwtGoogle", Roles = "Admin")]
    //[Authorize(Roles = "STUDENT")]
    public class StudentController : ControllerBase
    {

        private readonly ILogger<StudentController> _logger;
        private readonly StudentDbContext _dbContext;
        private readonly IMapper _mapper;
        //private readonly IStudentRepository _studentRepo;
        private readonly ICollegeRepository<Department> _departRepo;
        private readonly ICollegeRepository<Students> _studentRepo;
        private readonly APIResponse _apiResponse;

        public StudentController(ILogger<StudentController> logger, StudentDbContext dbContext, IMapper mapper, ICollegeRepository<Students> studentRepo, ICollegeRepository<Department> departRepo)
        {
            _logger = logger;
            _dbContext = dbContext;
            _mapper = mapper;
            _studentRepo = studentRepo;
            _departRepo = departRepo;
            _apiResponse = new();
        }
        [HttpGet]
        //[AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        [Route("All", Name = "GetAllStudents")]
        public async Task<ActionResult<APIResponse>> GetAllStudentAsync()
        {
            try
            {

            _logger.LogInformation("Getting all students from database");


            var students = await _studentRepo.GetAllAsync();
            _apiResponse.Data = _mapper.Map<List<StudentDto>>(students);
            _apiResponse.Status =true;
            _apiResponse.StatusCode = HttpStatusCode.OK;

            return Ok(_apiResponse);

            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }

        }

        [HttpGet("{id:int}", Name = "GetStudentById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetStudentById(int id) {


            try
            {

            if (id <= 0)
            {
                _logger.LogWarning("Bad request");
                return BadRequest();
            }
            //var student = await _dbContext.Students.Where(n => n.Id == id).FirstOrDefaultAsync();
            var student = await _studentRepo.GetAsync(student => student.Id == id);

            if (student == null)
            {
                _logger.LogError("student not found");
                return NotFound($"The student with Id{id} not found");
            }

            //StudentDto studentDto = new StudentDto
            //{
            //    Address = student.Address,
            //    Email = student.Email,
            //    Id = id,
            //    Name = student.Name,
            //};

            //using AutoMapper
            _apiResponse.Data = _mapper.Map<StudentDto>(student);
            _apiResponse.Status = true;
            _apiResponse.StatusCode = HttpStatusCode.OK;
            return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }
        [HttpGet("{name:alpha}", Name = "GetStudentByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetStudentByNameAsync(string name)
        {
            try
            {

            if (string.IsNullOrEmpty(name))
                return BadRequest();
            // var student = await _dbContext.Students.Where(n => n.Name == name).FirstOrDefaultAsync();
            var student = await _studentRepo.GetAsync(student => student.Name.ToLower().Contains(name.ToLower()));

            if (student == null)
                return NotFound($"the student which name is {name} not found");

            //var studentDto = new StudentDto()
            //{
            //    Address = student.Address,
            //    Email = student.Email,
            //    Id = student.Id,
            //    Name = student.Name,
            //};

            var studentDto = _mapper.Map<StudentDto>(student);
            return Ok(studentDto);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPost]
        [Route("create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> CreateStudentAsync([FromBody] StudentDto model)
        {

            try
            {

            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(model.StudentName))
            {
                return BadRequest("Student name is required");
            }

                // if (model.AdmissionDate < DateTime.Now)
                //{
                //  ModelState.AddModelError("AdmissionDate Error", "Date error issue");
                //return BadRequest(ModelState);
                //}

                //Students students = new Students
                //{

                //    Name = model.Name,
                //    Address = model.Address,
                //    Email = model.Email,

                //    //Password = model.Password,
                //    //ConfirmPassword = model.ConfirmPassword
                //};
                if (model.DepartmentId.HasValue)
                {
                    var dept = await _departRepo.GetAsync(d => d.Id == model.DepartmentId);
                    if (dept == null)
                        return NotFound("Department does not exist");
                }
            var students = _mapper.Map<Students>(model);
            // await _dbContext.Students.AddAsync(students);
            //await _dbContext.SaveChangesAsync();

            var result = await _studentRepo.CreateAsync(students);

            model.Id = result.Id;
            _apiResponse.Data = model; 
            _apiResponse.Status = true;
            _apiResponse.StatusCode = HttpStatusCode.OK;
            

            //status 201
            return CreatedAtRoute("GetStudentById", new { id = model.Id },  _apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> UpdateStudentAsync([FromBody] StudentDto model)
        {
            try
            {

            if (model == null || model.Id <= 0)
                return BadRequest();

            //var existingStudent = await _dbContext.Students.AsNoTracking().Where(s => s.Id == model.Id).FirstOrDefaultAsync();
            var existingStudent = await _studentRepo.GetAsync(s => s.Id == model.Id, true);

            if (existingStudent == null)
                return BadRequest(ModelState);

            //method 1
            //existingStudent.Name = model.Name;
            //existingStudent.Address = model.Address;
            //existingStudent.Email = model.Email;

            //var updateStude = new Students()
            //{
            //    Id = existingStudent.Id,
            //    Name = model.Name,
            //    Address = model.Address,
            //    Email = model.Email,
            //};

            var updateStude = _mapper.Map<Students>(model);
            // _dbContext.Students.Update(updateStude);

            //await _dbContext.SaveChangesAsync();
            await _studentRepo.UpdateAsync(updateStude);

            return NoContent();
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPatch]
        [Route("{id:int}", Name = "EditExistingStudentPartial")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> UpdateStudentPartialAsync(int id, [FromBody] JsonPatchDocument<StudentDto> documentPatch)
        {
            try
            {

            if (documentPatch == null || id <= 0)
                return BadRequest();

            //var existingStudent = await _dbContext.Students.AsNoTracking().Where(s => s.Id == id).FirstOrDefaultAsync();
            var existingStudent = await _studentRepo.GetAsync(s => s.Id == id, true);
            if (existingStudent == null)
                return BadRequest(ModelState);

            //var studentDto = new Student Dto
            //{
            //    Name = existingStudent.Name,
            //    Address = existingStudent.Address,
            //    Email = existingStudent.Email,


            //};

            var studentDto = _mapper.Map<StudentDto>(existingStudent);

            documentPatch.ApplyTo(studentDto, ModelState);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            /* existingStudent.Name = studentDto.Name;
             existingStudent.Address = studentDto.Address;
             existingStudent.Email = studentDto.Email;*/

            existingStudent = _mapper.Map<Students>(studentDto);
            // _dbContext.Students.Update(existingStudent);
            //// _dbContext.Students.Update(existingStudent);
            // await _dbContext.SaveChangesAsync();
            await _studentRepo.UpdateAsync(existingStudent);

            return NoContent();
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpDelete]
        [Route("{id}", Name = "DeleteStudentById")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<APIResponse>> DeleteStudentById(int id)
        {
            try
            {

            if (id <= 0)
                return BadRequest();
            //var student = await _dbContext.Students.AsNoTracking().Where(s => s.Id == id).FirstOrDefaultAsync();
            var student = await _studentRepo.GetAsync(s => s.Id == id);
            if (student == null)
                return NotFound($"The student with Id {id} not found");
            await _studentRepo.DeleteAsync(student);
            // _dbContext.Students.Remove(student);
            //await _dbContext.SaveChangesAsync();

            _apiResponse.Data = true;
            _apiResponse.Status = true;
            _apiResponse.StatusCode = HttpStatusCode.OK;
            
            return Ok(true);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }
    
    }
    
}

//metod to get all data
//linq method 1
//var student = await _dbContext.Students.Select(s => new StudentDto()
//{
//    Id = s.Id,
//    Name = s.Name,
//    Address = s.Address,
//    Email = s.Email,
//}).ToListAsync();

//method 2
//foreach (var item in _dbContext.Students)
//{
//    StudentDto student = new StudentDto()
//    {
//        Id = item.Id,
//        Name = item.Name,
//        Address = item.Address,
//        Email = item.Email,

//    };
//students.Add(student);
//};

//method 3 using automapper
//var student = await _dbContext.Students.ToListAsync();
//var studentDtoData = _mapper.Map<List<StudentDto>>(student);

//method 4
//     var students = await _dbContext.Students
//.ProjectTo<StudentDto>(_mapper.ConfigurationProvider)
//.ToListAsync();
