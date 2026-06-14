using College_App.Data;
using College_App.Models;
using College_App.Service;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _service;
        private readonly APIResponse _apiResponse;
        public ScheduleController(IScheduleService service)
        {
            _service = service;
            _apiResponse = new  ();
        }

        [HttpPost("Create")]
        public async Task<APIResponse> Create(ScheduleDto dto)
        {
            try
            {
                var data = await _service.CreateAsync(dto);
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

        [HttpGet("All")]
        public async Task<APIResponse> GetAll() { 
        
            try {
            var data = await _service.GetAllAsync();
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
