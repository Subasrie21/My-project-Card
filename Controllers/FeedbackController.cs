using CardProject.Models;
using CardProject.Respository;
using Microsoft.AspNetCore.Mvc;

namespace CardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly FeedbackRepository _repository;

        public FeedbackController(FeedbackRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("SubmitFeedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackModel feedback)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (feedback.Rating < 1 || feedback.Rating > 5)
                return BadRequest(new { status = "Error", message = "Rating must be between 1 and 5" });

            try
            {
                var result = await _repository.InsertFeedback(feedback);

                return Ok(new { status = "Success", message = "Feedback submitted successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { status = "Error", message = "Failed to submit feedback", error = ex.Message });
            }
        }

        [HttpGet("GetAllFeedback")]
        public IActionResult GetAllFeedback()
        {
            try
            {
                var feedbackList = _repository.GetAllFeedback();

                if (feedbackList == null || !feedbackList.Any())
                    return NotFound(new { status = "Error", message = "No feedback records found" });

                return Ok(new { status = "Success", message = "Feedback retrieved successfully", data = feedbackList });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { status = "Error", message = "Failed to retrieve feedback", error = ex.Message });
            }
        }
    }
}
