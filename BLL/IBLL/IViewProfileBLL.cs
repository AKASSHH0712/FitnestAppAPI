using DTOs.ProfileView;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IBLL
{
    public interface IViewProfileBLL
    {
        ApiResponse<ProfileResponse> ViewProfile(int userId);

        ApiResponse<object> EditProfile(EditProfileRequest request);

        ApiResponse<object> ChangePassword(ChangePasswordRequest request);
    }
}
