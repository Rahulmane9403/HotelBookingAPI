using System.Data;
using HotelBookingAPI.Connection;
using HotelBookingAPI.DTOs.FeedbackDTOs;
using HotelBookingAPI.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackRepository _feedbackRepository;

        public FeedbackController(IFeedbackRepository feedbackRepository)
        {
            _feedbackRepository = feedbackRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFeedbacks()
        {
            var feedbacks = await _feedbackRepository.GetAllFeedbacksAsync();
            return Ok(feedbacks);
        }

        [HttpPost]
        public async Task<IActionResult> AddFeedback([FromBody] FeedbackRequestDTO request)
        {
            var result = await _feedbackRepository.AddFeedbackAsync(request);
            if (result.Status)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }

}
