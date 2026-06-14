using DTOs.Event_Model;
using General.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IBLL
{
    public interface IEventsBLL
    {
        public ApiResponse<List<EventResponse>> GetEvents();
        public ApiResponse<List<CommunityFeedResponse>> GetCommunityFeed();
        public ApiResponse<AddEventResponse> AddEvent(AddEventRequest request);
        public ApiResponse<AddCommentResponse> AddComment(AddCommentRequest request);
    }
}
