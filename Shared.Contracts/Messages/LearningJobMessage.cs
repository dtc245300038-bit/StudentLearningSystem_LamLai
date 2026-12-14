
namespace Shared.Contracts.Messages;

public class LearningJobMessage
{
    public Guid RequestId { get; set; }

    public string StudentCode { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; }
}
