using College_App.Data.DTO_s;
using College_App.Models;
using College_App.Service;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;
        private readonly APIResponse _apiResponse;
        public PaymentController(IPaymentService service)
        {
            _service = service;
            _apiResponse = new();
        }

        [HttpPost("Create")]
        public async Task<APIResponse> Create(PaymentDto dto)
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

        [HttpPost("MarkAsPaid")]
        public async Task<APIResponse> MarkAsPaid(string reference)
        {
            try
            {
               var data = await _service.MarkAsPaid(reference);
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
        public async Task<APIResponse> GetAll()
        {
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
