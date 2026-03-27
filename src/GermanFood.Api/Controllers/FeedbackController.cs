using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GermanFood.Api.Controllers;

/// <summary>
/// API controller for submitting and retrieving customer feedback.
/// Base route: /api/feedback
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FeedbackController : ControllerBase
{
    private readonly IFeedbackService _feedbackService;

    /// <summary>
    /// Initializes the controller with the feedback service dependency.
    /// </summary>
    /// <param name="feedbackService">Business logic service for feedback operations.</param>
    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    /// <summary>
    /// Returns all published customer feedback entries sorted by most recent first.
    /// Email addresses are masked for privacy in the response.
    /// </summary>
    /// <returns>A list of <see cref="FeedbackDto"/> objects.</returns>
    /// <response code="200">Returns the list of feedback entries.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FeedbackDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetAll()
    {
        var feedback = await _feedbackService.GetAllAsync();
        return Ok(feedback);
    }

    /// <summary>
    /// Submits a new customer feedback entry.
    /// The request body is validated via DataAnnotations before processing.
    /// </summary>
    /// <param name="request">The feedback submission payload.</param>
    /// <returns>The newly created feedback entry as a <see cref="FeedbackDto"/>.</returns>
    /// <response code="201">Feedback was created successfully.</response>
    /// <response code="400">Validation failed — see error details in the response body.</response>
    [HttpPost]
    [ProducesResponseType(typeof(FeedbackDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FeedbackDto>> Create([FromBody] CreateFeedbackRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _feedbackService.CreateAsync(request);
        return CreatedAtAction(nameof(GetAll), created);
    }
}
