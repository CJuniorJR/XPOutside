using Discord;
using Discord.WebSocket;
using XPOutside.Discord.Commands.Interfaces;
using XPOutside.Domain.Entities;
using XPOutside.Infrastructure;

namespace XPOutside.Discord.Commands;

internal class ProfileCommand : IDiscordCommand
{
    private readonly AppDbContext _context;

    public string Name => "profile";

    public ProfileCommand(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(SocketSlashCommand command)
    {
        var discordUserId = command.User.Id;

        var user = _context.Users
            .FirstOrDefault(u => u.DiscordUserId == discordUserId);

        if (user == null)
        {
            user = new User(discordUserId);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        await command.RespondAsync(
            $"{command.User.Username} have {user.TotalXp} Total XP! | Level {user.Level}"
        );
    }

    public async Task RegisterAsync(SocketGuild guild)
    {
        var builder = new SlashCommandBuilder()
            .WithName(Name)
            .WithDescription("Get User Profile");

        await guild.CreateApplicationCommandAsync(builder.Build());
    }
}
