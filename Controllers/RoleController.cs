using AutoMapper;
using College_App.Data;
using College_App.Data.Repository;
using College_App.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly ICollegeRepository<Role> _roleRepo;
        private readonly IMapper _mapper;
        private readonly APIResponse _apiResponse;

        public RoleController(ICollegeRepository<Role> roleRepo, IMapper mapper)
        {
            _apiResponse = new();
            _roleRepo = roleRepo;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("CreateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        public async Task<ActionResult<APIResponse>> CreateRoleAsync(RoleDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest();

                Role role = _mapper.Map<Role>(dto);
                role.IsDeleted = false;
                role.IsActive = true;
                role.ModifiedDate = DateTime.UtcNow;
                role.CreatedDate = DateTime.UtcNow;

                var result = await _roleRepo.CreateAsync(role);
                dto.Id = result.Id;
                _apiResponse.Data = dto;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;

                return Ok(_apiResponse);
                // return CreatedAtRoute("GetRoleById", new {id = dto.Id}, _apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpGet("{id:int}", Name = "GetRoleById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetRoleById(int id)
        {
            try
            {
                if (id <= 0) return BadRequest();

                var Role = await _roleRepo.GetAsync(role => role.Id == id);
                if (Role == null)
                    return NotFound($"The role with Id {id} not found");

                _apiResponse.Data = _mapper.Map<RoleDto>(Role);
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

        [HttpGet("{name:alpha}", Name = "GetRoleByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetRoleByName(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name))
                    return BadRequest();

                var Role = await _roleRepo.GetAsync(role => role.RoleName == name);
                if (Role == null)
                    return NotFound($"The role with name {name} not found");

                _apiResponse.Data = _mapper.Map<RoleDto>(Role);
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

        [HttpGet]
        [Route("All", Name = "GetAllRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetAllRole()
        {
            try
            {
                var role = await _roleRepo.GetAllAsync();
                _apiResponse.Data = _mapper.Map<List<RoleDto>>(role);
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

        [HttpPut]
        [Route( "UpdateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        public async Task<ActionResult<APIResponse>> UpdatelRole(RoleDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                    return BadRequest();

                var existingRole = await _roleRepo.GetAsync(role => role.Id == dto.Id, true);
                if (existingRole == null)
                    return BadRequest($"Role not found with id: {dto.Id} to update");
                //var newRole = _mapper.Map<Role>(existingRole);
                _mapper.Map(dto, existingRole);

                await _roleRepo.UpdateAsync(existingRole);

                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Data = existingRole;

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

        [HttpDelete]
        [Route("DeleteRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        public async Task<ActionResult<APIResponse>> DeleteRole(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest();

                var role = await _roleRepo.GetAsync(role => role.Id == id);
                if (role == null)
                    return NotFound($"Role with id: {role.Id} not found");
                await _roleRepo.DeleteAsync(role);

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

//"email": "Emmanuelanu@gmail.com",
//  "password": "1234",
//  "policy": "Google"

//eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJlbWFpbCI6IkVtbWFudWVsYW51QGdtYWlsLmNvbSIsInJvbGUiOiJBZG1pbiIsIm5iZiI6MTc3NDcxMDM2NCwiZXhwIjoxNzc0NzI0NzY0LCJpYXQiOjE3NzQ3MTAzNjQsImlzcyI6Ikdvb2dsZUF1dGhlbnRpY2F0aW9uIiwiYXVkIjoiR29vZ2xlIn0.aK_YkKaEVlv1ObrX5kwAWSHAar8QfTF1mlIuJ5YrxpHB4TTerj5DLBl - cS2FQsCWsTOJfJS - Z6uhwP5gpLj8yQ