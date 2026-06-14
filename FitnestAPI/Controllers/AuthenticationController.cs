using BLL.BLLService;
using BLL.IBLL;
using DTOs.AuthModels;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;

namespace FitnestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationBLL _authBLL;

        public AuthenticationController(IAuthenticationBLL authentication)
        {
            _authBLL = authentication;
        }


        [HttpGet("GetLoginDetails")]
        public IActionResult GetLoginDetails()
        {
            var response = _authBLL.GetLoginDetails();

            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost("signup")]
        public IActionResult Signup(SignupRequest request)
        {
            var result = _authBLL.Signup(request);
            return StatusCode(result.ResponseCode, result);
        }

        [HttpPost("login")]
        public IActionResult Login(
            LoginRequest request)
        {
            var result = _authBLL.Login(request);
            return StatusCode(result.ResponseCode, result);
        }
    }
}