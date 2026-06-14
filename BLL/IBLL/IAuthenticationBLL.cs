using DTOs;
using DTOs.AuthModels;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IBLL
{
    public interface IAuthenticationBLL
    {
        ApiResponse<List<LoginModel>> GetLoginDetails();
        ApiResponse<LoginResponse> Login(LoginRequest request);
        ApiResponse<object> Signup(SignupRequest request);
    }
}
