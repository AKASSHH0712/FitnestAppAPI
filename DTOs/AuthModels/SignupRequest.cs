using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.AuthModels
{
    public class SignupRequest
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }
    }
    public class LoginRequest
    {
        public string Email { get; set; }

        public string Password { get; set; }
    }
    public class LoginResponse
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Token { get; set; }
    }
    public class SignupResponse
    {
        public bool Status { get; set; }

        public int Code { get; set; }

        public string Message { get; set; }
    }
}
