using DTOs.Event_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.IDAL
{
    public interface IEventsDAL
    {
        public List<EventResponse> GetEvents();

        public List<CommunityFeedResponse> GetCommunityFeed();
        public AddEventResponse AddEvent(AddEventRequest request);

        public AddCommentResponse AddComment(AddCommentRequest request);
    }
}
