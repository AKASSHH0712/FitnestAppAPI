using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.ProfileView
{
    public class ProfileViewRequest
    {
        public int UserId { get; set; }
    }
    public class EditProfileRequest
    {
        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }
    }

    public class ChangePasswordRequest
    {
        public int UserId { get; set; }

        public string CurrentPassword { get; set; }

        public string NewPassword { get; set; }
    }
    public class ProfileResponse
    {
        public string UserName { get; set; }

        public string Email { get; set; }
    }
}
