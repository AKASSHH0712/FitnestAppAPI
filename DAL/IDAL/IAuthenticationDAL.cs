using DTOs;
using DTOs.AuthModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IDAL
{
    public interface IAuthenticationDAL
    {
        public List<LoginModel> GetLoginDetails();
        public LoginResponse Login(LoginRequest request);
        public SignupResponse Signup(SignupRequest request);
    }
}
