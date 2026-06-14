using BLL.BLLService;
using BLL.IBLL;
using DAL.IDAL;
using DTOs.Event_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitnestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventsBLL _events;
        public EventsController(IEventsBLL events)
        {
            _events = events;
        }
        [HttpGet("events")]
        public IActionResult GetEvents()
        {
            var result = _events.GetEvents();
            return StatusCode(result.ResponseCode, result);
        }

        [HttpGet("communityfeed")]
        public IActionResult GetCommunityFeed()
        {
            var result = _events.GetCommunityFeed();
            return StatusCode(result.ResponseCode, result);
        }

        [HttpPost("addevents")]
        public IActionResult AddEvent([FromBody] AddEventRequest request)
        {
            var result = _events.AddEvent(request);

            return StatusCode(result.ResponseCode, result);
        }

        [HttpPost("addcommunityfeed")]
        public IActionResult AddComment([FromBody] AddCommentRequest request)
        {
            var result = _events.AddComment(request);

            return StatusCode(result.ResponseCode, result);
        }
    }
}
