using Microsoft.AspNetCore.Mvc;
using ReviewService.Models;
using ReviewService.Services;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly MongoReviewService _reviewService;

    public ReviewsController(MongoReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    public async Task<IActionResult> PostReview(Review newReview)
    {
        newReview.CreatedAt = DateTime.UtcNow;
        await _reviewService.CreateAsync(newReview);

        return CreatedAtAction(nameof(GetByProductId), new { productId = newReview.ProductId }, newReview);
    }

    [HttpGet("product/{productId:int}")]
    public async Task<ActionResult<List<Review>>> GetByProductId(int productId)
    {
        var reviews = await _reviewService.GetByProductIdAsync(productId);

        if (reviews == null || !reviews.Any())
        {
            return NotFound();
        }

        return Ok(reviews);
    }
}
