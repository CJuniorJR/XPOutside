namespace XPOutside.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public ulong DiscordUserId { get; set; }

    public int TotalXp { get; set; }
    public int WeeklyXp { get; set; }

    public int Level { get; set; }

    public int CurrentStreak { get; set; }
    public int BestStreak { get; set; }

    public DateTime? LastTaskDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public User(ulong discordUserId)
    {
        Id = Guid.NewGuid();
        DiscordUserId = discordUserId;
        CreatedAt = DateTime.UtcNow;
    }

    public int CalculateLevel()
    {
        if (TotalXp < 100) return 1;
        if (TotalXp < 300) return 2;
        if (TotalXp < 700) return 3;
        if (TotalXp < 1500) return 4;
        return 5;
    }

    public void AddXp(int xp)
    {
        TotalXp += xp;
        Level = CalculateLevel();
    }
}
