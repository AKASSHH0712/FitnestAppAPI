using DAL.IDAL;
using DTOs;
using DTOs.AuthModels;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.DALService
{
    public class AuthenticationDAL : IAuthenticationDAL
    {
        private readonly IConfiguration _configuration;

        public AuthenticationDAL(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<LoginModel> GetLoginDetails()
        {
            List<LoginModel> loginList = new List<LoginModel>();

            string connString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT Id, UserName, Password, Email, CreatedDate FROM Login";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loginList.Add(new LoginModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserName = reader["UserName"].ToString(),
                                Password = reader["Password"].ToString(),
                                Email = reader["Email"].ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            });
                        }
                    }
                }
            }
            return loginList;
        }

        public SignupResponse Signup(SignupRequest request)
        {
            using var con = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            con.Open();
            using var cmd = new MySqlCommand("SP_UserSignup", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_FirstName", request.FirstName);
            cmd.Parameters.AddWithValue("p_LastName", request.LastName);
            cmd.Parameters.AddWithValue("p_Email", request.Email);
            cmd.Parameters.AddWithValue("p_Password", request.Password);
            using var reader = cmd.ExecuteReader();
            SignupResponse res = new SignupResponse();
            if (reader.Read())
            {
                res.Status= Convert.ToInt32(reader["ResponseStatus"]) == 1;
                res.Message= reader["ResponseMessage"].ToString();
                return (res);
            }
            res.Status = false;
            res.Message= "Failed";
            return res;
        }

        public LoginResponse Login(LoginRequest request)
        {
            LoginResponse response = null;
            using MySqlConnection con = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            con.Open();
            using MySqlCommand cmd = new MySqlCommand("SP_UserLogin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_Email", request.Email);
            cmd.Parameters.AddWithValue("p_Password", request.Password);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                response = new LoginResponse
                {
                    UserId = Convert.ToInt32(reader["Id"]),
                    UserName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString(),
                    Token = Guid.NewGuid().ToString()
                };
            }
            return response;
        }
    }
}
