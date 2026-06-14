using BLL.IBLL;
using DAL.DALService;
using DAL.IDAL;
using DTOs;
using DTOs.AuthModels;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.BLLService
{
    public class AuthenticationBLL : IAuthenticationBLL
    {
        private readonly IAuthenticationDAL _authenticationDAL;

        public AuthenticationBLL(IAuthenticationDAL authenticationDAL)
        {
            _authenticationDAL = authenticationDAL;
        }

        public ApiResponse<List<LoginModel>> GetLoginDetails()
        {
            try
            {
                var result = _authenticationDAL.GetLoginDetails();

                return ResponseHelper.Success(result, "Login details fetched successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Failure<List<LoginModel>>(ex.Message, 500);
            }
        }

        public ApiResponse<object> Signup(SignupRequest request)
        {
            var result = _authenticationDAL.Signup(request);

            return new ApiResponse<object>
            {
                ResponseStatus = result.Status,
                ResponseCode = result.Status? 200 : 400,
                ResponseMessage = result.Message,
                ResponseData = null
            };
        }

        public ApiResponse<LoginResponse> Login(LoginRequest request)
        {
            var user = _authenticationDAL.Login(request);
            if (user == null)
            {
                return new ApiResponse<LoginResponse>
                {
                    ResponseStatus = false,
                    ResponseCode = 401,
                    ResponseMessage = "Invalid Credentials"
                };
            }
            return new ApiResponse<LoginResponse>
            {
                ResponseStatus = true,
                ResponseCode = 200,
                ResponseMessage = "Login Successful",
                ResponseData = user
            };
        }
    }
}
