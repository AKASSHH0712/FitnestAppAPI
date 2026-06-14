using DAL.IDAL;
using DTOs.Event_Model;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.DALService
{
    public class EventsDAL : IEventsDAL
    {
        private readonly IConfiguration _configuration;

        public EventsDAL(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public List<EventResponse> GetEvents()
        {
            var list = new List<EventResponse>();

            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_GetEvents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new EventResponse
                {
                    EventId = Convert.ToInt32(reader["EventId"]),
                    EventName = reader["EventName"].ToString(),
                    EventDescription = reader["EventDescription"].ToString(),
                    EventDate = Convert.ToDateTime(reader["EventDate"]),
                    Location = reader["Location"].ToString()
                });
            }

            return list;
        }

        public List<CommunityFeedResponse> GetCommunityFeed()
        {
            var list = new List<CommunityFeedResponse>();

            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_GetCommunityFeed", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new CommunityFeedResponse
                {
                    CommentId = Convert.ToInt32(reader["CommentId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    CommentText = reader["CommentText"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                });
            }

            return list;
        }
        public AddEventResponse AddEvent(AddEventRequest request)
        {
            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_AddEvent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_EventName", request.EventName);
            cmd.Parameters.AddWithValue("p_EventDescription", request.EventDescription);
            cmd.Parameters.AddWithValue("p_EventDate", request.EventDate);
            cmd.Parameters.AddWithValue("p_Location", request.Location);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new AddEventResponse
                {
                    ResponseStatus = Convert.ToInt32(reader["ResponseStatus"]) == 1,
                    ResponseMessage = reader["ResponseMessage"].ToString(),
                    ResponseCode = Convert.ToInt32(reader["ResponseStatus"]) == 1 ? 200 : 400
                };
            }

            return new AddEventResponse
            {
                ResponseStatus = false,
                ResponseMessage = "Failed to add event",
                ResponseCode = 500
            };
        }

        public AddCommentResponse AddComment(AddCommentRequest request)
        {
            using var con = new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            using var cmd = new MySqlCommand("SP_AddCommunityComment", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_UserId", request.UserId);
            cmd.Parameters.AddWithValue("p_CommentText", request.CommentText);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new AddCommentResponse
                {
                    ResponseStatus = Convert.ToInt32(reader["ResponseStatus"]) == 1,
                    ResponseMessage = reader["ResponseMessage"].ToString(),
                    ResponseCode = Convert.ToInt32(reader["ResponseStatus"]) == 1 ? 200 : 400
                };
            }

            return new AddCommentResponse
            {
                ResponseStatus = false,
                ResponseMessage = "Failed to add comment",
                ResponseCode = 500
            };
        }
    }
}
    

