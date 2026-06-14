using DTOs.ProfileView;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IDAL
{
    public interface IViewProfileDAL
    {
        public ProfileResponse ViewProfile(int userId);

        public bool EditProfile(EditProfileRequest request);

        public (bool status, string message) ChangePassword(ChangePasswordRequest request);
    }
}
