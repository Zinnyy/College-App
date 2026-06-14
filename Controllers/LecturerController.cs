using College_App.Data.DTO_s;
using College_App.Models;
using College_App.Service;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturerController : ControllerBase
    {
        private readonly ILecturerService _lecturerService;
        private readonly APIResponse _apiResponse;
        public LecturerController(ILecturerService lecturerService)
        {
            _lecturerService = lecturerService;
            _apiResponse = new();
        }

        [HttpPost("Create")]
        public async Task<APIResponse> Create(LecturerDto dto)
        {
            try
            {
                var result = await _lecturerService.CreateAsync(dto);
                _apiResponse.Data = result;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return (_apiResponse);

            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpGet("All")]
        public async Task<APIResponse> GetAll()
        {
            try { 
            var data = await _lecturerService.GetAllAsync();
                _apiResponse.Data = data;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return (_apiResponse);

            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpGet("{id}")]
        public async Task<APIResponse> GetById(int id)
        {
            try
            {
                var data = await _lecturerService.GetByIdAsync(id);
                _apiResponse.Data = data;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return (_apiResponse);

            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpPut("Update")]
        public async Task<APIResponse> Update(LecturerDto dto)
        {
            try
            {
                var data = await _lecturerService.UpdateAsync(dto);
                _apiResponse.Data = data;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return (_apiResponse);

            }
            catch (Exception ex)
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        [HttpDelete("Delete")]
        public async Task<APIResponse> Delete(int id)
        {
            try
            {
                 var data = await _lecturerService.DeleteAsync(id);
                _apiResponse.Data = data;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return (_apiResponse);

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
