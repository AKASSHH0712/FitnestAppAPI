using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.Event_Model
{
    public class EventResponse
    {
        public int EventId { get; set; }

        public string EventName { get; set; }

        public string EventDescription { get; set; }

        public DateTime EventDate { get; set; }

        public string Location { get; set; }
    }

    public class CommunityFeedResponse
    {
        public int CommentId { get; set; }

        public int UserId { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedDate { get; set; }
    }
    public class AddEventRequest
    {
        public string EventName { get; set; }

        public string EventDescription { get; set; }

        public DateTime EventDate { get; set; }

        public string Location { get; set; }
    }
    public class AddCommentRequest
    {
        public int UserId { get; set; }

        public string CommentText { get; set; }
    }

    public class AddEventResponse
    {
        public bool ResponseStatus { get; set; }

        public int ResponseCode { get; set; }

        public string ResponseMessage { get; set; }
    }
    public class AddCommentResponse
    {
        public bool ResponseStatus { get; set; }

        public int ResponseCode { get; set; }

        public string ResponseMessage { get; set; }
    }
}
