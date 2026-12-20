
namespace Shared.Contracts.Messages;

public class LearningRequestCompletedEvent
{
    // Ma dinh danh duy nhat cua su kien
    public Guid EventId { get; set; } = Guid.NewGuid();

    // Phien ban cua cau truc su kien
    public int EventVersion { get; set; } = 1;

    // Ma yeu cau tra cuu
    public Guid RequestId { get; set; }

    // Ma sinh vien
    public string StudentCode { get; set; } = string.Empty;

    // Ket qua tra cuu
    public string Result { get; set; } = string.Empty;

    // Thoi diem hoan thanh
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
