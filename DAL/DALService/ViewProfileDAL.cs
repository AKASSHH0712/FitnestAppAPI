using DAL.IDAL;
using DTOs.ProfileView;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.DALService
{
    public class ViewProfileDAL: IViewProfileDAL
    {
        private readonly IConfiguration _configuration;

        public ViewProfileDAL(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ProfileResponse ViewProfile(int userId)
        {
            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_ViewProfile", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_UserId", userId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new ProfileResponse
                {
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString()
                };
            }

            return null;
        }
        public bool EditProfile(EditProfileRequest request)
        {
            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_EditProfile", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_UserId", request.UserId);
            cmd.Parameters.AddWithValue("p_FirstName", request.FirstName);
            cmd.Parameters.AddWithValue("p_LastName", request.LastName);
            cmd.Parameters.AddWithValue("p_Email", request.Email);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Convert.ToInt32(reader["ResponseStatus"]) == 1;
            }

            return false;
        }
        public (bool status, string message) ChangePassword(ChangePasswordRequest request)
        {
            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_ChangePassword", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_UserId", request.UserId);
            cmd.Parameters.AddWithValue("p_CurrentPassword", request.CurrentPassword);
            cmd.Parameters.AddWithValue("p_NewPassword", request.NewPassword);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return (
                    Convert.ToInt32(reader["ResponseStatus"]) == 1,
                    reader["ResponseMessage"].ToString()
                );
            }

            return (false, "Something went wrong");
        }
    }
}
