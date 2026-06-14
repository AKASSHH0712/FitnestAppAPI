using BLL.IBLL;
using DAL.IDAL;
using DTOs.Event_Model;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.BLLService
{
    public class EventsBLL : IEventsBLL
    {
        private readonly IEventsDAL _authenticationDAL;

        public EventsBLL(IEventsDAL authenticationDAL)
        {
            _authenticationDAL = authenticationDAL;
        }

        public ApiResponse<List<EventResponse>> GetEvents()
        {
            var result = _authenticationDAL.GetEvents();

            return new ApiResponse<List<EventResponse>>
            {
                ResponseStatus = true,
                ResponseCode = 200,
                ResponseMessage = "Events fetched successfully",
                ResponseData = result
            };
        }

        public ApiResponse<List<CommunityFeedResponse>> GetCommunityFeed()
        {
            var result = _authenticationDAL.GetCommunityFeed();

            return new ApiResponse<List<CommunityFeedResponse>>
            {
                ResponseStatus = true,
                ResponseCode = 200,
                ResponseMessage = "Community feed fetched successfully",
                ResponseData = result
            };
        }

        public ApiResponse<AddEventResponse> AddEvent(AddEventRequest request)
        {
            var result = _authenticationDAL.AddEvent(request);

            return new ApiResponse<AddEventResponse>
            {
                ResponseStatus = result.ResponseStatus,
                ResponseCode = result.ResponseCode,
                ResponseMessage = result.ResponseMessage,
                ResponseData = result
            };
        }

        public ApiResponse<AddCommentResponse> AddComment(AddCommentRequest request)
        {
            var result = _authenticationDAL.AddComment(request);

            return new ApiResponse<AddCommentResponse>
            {
                ResponseStatus = result.ResponseStatus,
                ResponseCode = result.ResponseCode,
                ResponseMessage = result.ResponseMessage,
                ResponseData = result
            };
        }
    }
}
