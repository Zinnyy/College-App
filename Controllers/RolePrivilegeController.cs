
using AutoMapper;
using College_App.Data;
using College_App.Data.Repository;
using College_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors(PolicyName = "AllowOnlyMicrosft")]
    //[Authorize(AuthenticationSchemes ="JwtMicrosoft", Roles = "Admin")]
    public class RolePrivilegeController : ControllerBase
    {

        private readonly ICollegeRepository<RolePrivilege> _roleRepo;
        private readonly IMapper _mapper;
        private readonly APIResponse _apiResponse;

        public RolePrivilegeController(ICollegeRepository<RolePrivilege> roleRepo, IMapper mapper)
        {
            _apiResponse = new();
            _roleRepo = roleRepo;
            _mapper = mapper;
        }
        [HttpPost]
        [Route("CreateRolePrivilege")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        public async Task<ActionResult<APIResponse>> CreateRolePrivilegeAsync(RolePrivilegeDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest();

                RolePrivilege role = _mapper.Map<RolePrivilege>(dto);
                role.IsDeleted = false;
                role.IsActive = true;
                role.ModifiedDate = DateTime.UtcNow;
                role.CreatedDate = DateTime.UtcNow;

                var result = await _roleRepo.CreateAsync(role);
                dto.Id = result.Id;
                _apiResponse.Data = dto;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;

                //return Ok(_apiResponse);
                return CreatedAtRoute("GetRoleById", new {id = dto.Id}, _apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpGet("{id:int}", Name = "GetRolePrivilegeById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetRolePrivilegeById(int id)
        {
            try
            {
                if (id <= 0) return BadRequest();

                var Role = await _roleRepo.GetAsync(role => role.Id == id);
                if (Role == null)
                    return NotFound($"The roleprivilege with Id {id} not found");

                _apiResponse.Data = _mapper.Map<RolePrivilegeDto>(Role);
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

        [HttpGet("{name:alpha}", Name = "GetRolePrivilegeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetRolePrivilegeByName(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name))
                    return BadRequest();

                var Role = await _roleRepo.GetAsync(role => role.RolePrivilegeName == name);
                if (Role == null)
                    return NotFound($"The roleprivilege with name {name} not found");

                _apiResponse.Data = _mapper.Map<RolePrivilegeDto>(Role);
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
        [Route("All", Name = "GetAllRolePrivilege")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetAllRolePrivilege()
        {
            try
            {
                var role = await _roleRepo.GetAllAsync();
                _apiResponse.Data = _mapper.Map<List<RolePrivilegeDto>>(role);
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
        [Route("AllByRoleId", Name = "GetAllRolePrivilegeByRoleId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        public async Task<ActionResult<APIResponse>> GetAllRolePrivilegeByRoleId(int roleId)
        {
            try
            {
                var role = await _roleRepo.GetAllByFilterAsync(role => role.RoleId == roleId );
                _apiResponse.Data = _mapper.Map<List<RolePrivilegeDto>>(role);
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
        [Route("UpdateRolePrivilege")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        public async Task<ActionResult<APIResponse>> UpdatelRolePrivilege(RolePrivilegeDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                    return BadRequest();

                var existingRole = await _roleRepo.GetAsync(role => role.Id == dto.Id, true);
                if (existingRole == null)
                    return BadRequest($"Roleprivilege not found with id: {dto.Id} to update");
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
        [Route("DeleteRolePrivilege")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        public async Task<ActionResult<APIResponse>> DeleteRolePrivilege(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest();

                var role = await _roleRepo.GetAsync(role => role.Id == id);
                if (role == null)
                    return NotFound($"Rolprivilege with id: {role.Id} not found");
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
