using XPOutside.Domain.Enums;

namespace XPOutside.Domain.Entities;

public class TaskLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public TaskType TaskType { get; set; } // "treino", "estudo" etc

    public int XpGained { get; set; }

    public DateTime CreatedAt { get; set; }

    private static readonly Dictionary<TaskType, int> TaskXp = new()
    {
        { TaskType.Workout, 20 },
        { TaskType.Study, 20 },
        { TaskType.Read, 10 },
        { TaskType.Water, 5 },
        { TaskType.GoOut, 15 }
    };
}
