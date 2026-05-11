namespace ECommerce.Application.Features.Reviews.DTOs;

public class CreateReviewRequest
{
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
}
