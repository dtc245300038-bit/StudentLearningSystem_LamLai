
namespace Learning.Data;

public class LearningRequest
{
    public Guid RequestId { get; set; }

    public string StudentCode { get; set; } = string.Empty;

    public string Status { get; set; } = "Processing";

    public string? Result { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }
}
