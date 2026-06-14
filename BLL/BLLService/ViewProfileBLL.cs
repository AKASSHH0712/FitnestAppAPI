using BLL.IBLL;
using DAL.DALService;
using DAL.IDAL;
using DTOs.ProfileView;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.BLLService
{
    public class ViewProfileBLL: IViewProfileBLL
    {
        private readonly IViewProfileDAL _viewProfileDAL;

        public ViewProfileBLL(IViewProfileDAL viewProfileDAL)
        {
            _viewProfileDAL = viewProfileDAL;
        }

        public ApiResponse<ProfileResponse> ViewProfile(int userId)
        {
            var result = _viewProfileDAL.ViewProfile(userId);

            return new ApiResponse<ProfileResponse>
            {
                ResponseStatus = result != null,
                ResponseCode = result != null ? 200 : 404,
                ResponseMessage = result != null ? "Profile fetched successfully" : "User not found",
                ResponseData = result
            };
        }
        public ApiResponse<object> EditProfile(EditProfileRequest request)
        {
            var result = _viewProfileDAL.EditProfile(request);

            return new ApiResponse<object>
            {
                ResponseStatus = result,
                ResponseCode = result ? 200 : 400,
                ResponseMessage = result ? "Profile updated successfully" : "Update failed",
                ResponseData = null
            };
        }

        public ApiResponse<object> ChangePassword(ChangePasswordRequest request)
        {
            var result = _viewProfileDAL.ChangePassword(request);

            return new ApiResponse<object>
            {
                ResponseStatus = result.status,
                ResponseCode = result.status ? 200 : 400,
                ResponseMessage = result.message,
                ResponseData = null
            };
        }
    }
}
