using XPOutside.Domain.Enums;

namespace XPOutside.Domain.Entities;

public class TaskLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public TaskType TaskType { get; set; }

    public int XpGained { get; set; }

    public DateTime CreatedAt { get; set; }
}
