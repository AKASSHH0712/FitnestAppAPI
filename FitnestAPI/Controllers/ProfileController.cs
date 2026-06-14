using BLL.IBLL;
using DTOs.ProfileView;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitnestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IViewProfileBLL _viewProfileBLL;
        public ProfileController(IViewProfileBLL viewProfileBLLq)
        {
            _viewProfileBLL = viewProfileBLLq;
        }

        [HttpGet("profile/view")]
        public IActionResult ViewProfile(int userId)
        {
            var result = _viewProfileBLL.ViewProfile(userId);
            return StatusCode(result.ResponseCode, result);
        }

        [HttpPost("profile/edit")]
        public IActionResult EditProfile(EditProfileRequest request)
        {
            var result = _viewProfileBLL.EditProfile(request);
            return StatusCode(result.ResponseCode, result);
        }

        [HttpPost("changePassword")]
        public IActionResult ChangePassword(ChangePasswordRequest request)
        {
            var result = _viewProfileBLL.ChangePassword(request);
            return StatusCode(result.ResponseCode, result);
        }
    }
}
