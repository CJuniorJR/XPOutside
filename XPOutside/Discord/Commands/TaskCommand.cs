using Discord;
using Discord.WebSocket;
using XPOutside.Discord.Commands.Interfaces;
using XPOutside.Domain.Entities;
using XPOutside.Domain.Enums;
using XPOutside.Infrastructure;

namespace XPOutside.Discord.Commands;

internal class TaskCommand : IDiscordCommand
{
    private readonly AppDbContext _context;

    public string Name => "task";

    public TaskCommand(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegisterAsync(SocketGuild guild)
    {
        var option = new SlashCommandOptionBuilder()
            .WithName("tipo")
            .WithDescription("Tipo da tarefa")
            .WithType(ApplicationCommandOptionType.String)
            .WithRequired(true);


        foreach (var taskType in Enum.GetValues<TaskType>())
            option.AddChoice(taskType.ToString(), taskType.ToString());

        var builder = new SlashCommandBuilder()
            .WithName("task")
            .WithDescription("Registra uma atividade")
            .AddOption(option);

        await guild.CreateApplicationCommandAsync(builder.Build());
    }

    public async Task ExecuteAsync(SocketSlashCommand command)
    {
        var taskTypeString = command.Data.Options.First().Value.ToString();
        var discordUserId = command.User.Id;

        if (!Enum.TryParse<TaskType>(taskTypeString, true, out var taskType))
        {
            await command.RespondAsync("Tipo inválido.");
            return;
        }

        var user = _context.Users
            .FirstOrDefault(u => u.DiscordUserId == discordUserId);

        if (user == null)
        {
            user = new User(discordUserId);
            _context.Users.Add(user);
        }

        var xp = GetXp(taskType);

        user.AddXp(xp);

        await _context.SaveChangesAsync();

        await command.RespondAsync(
            $"{command.User.Username} ganhou {xp} XP! Total: {user.TotalXp} | Level {user.Level}"
        );
    }

    private int GetXp(TaskType taskType)
    {
        return taskType switch
        {
            TaskType.Workout => 20,
            TaskType.Study => 20,
            TaskType.Read => 10,
            TaskType.Water => 5,
            TaskType.GoOut => 15,
            _ => 5
        };
    }
}
