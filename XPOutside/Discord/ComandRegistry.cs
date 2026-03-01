using Discord.WebSocket;
using XPOutside.Discord.Commands.Interfaces;

namespace XPOutside.Discord;

public class CommandRegistry
{
    private readonly List<IDiscordCommand> _commands;

    public CommandRegistry(List<IDiscordCommand> commands)
    {
        _commands = commands;
    }

    public async Task RegisterAllAsync(SocketGuild guild)
    {
        foreach (var command in _commands)
        {
            await command.RegisterAsync(guild);
        }
    }

    public async Task HandleAsync(SocketSlashCommand command)
    {
        var handler = _commands
            .FirstOrDefault(c => c.Name == command.Data.Name);

        if (handler != null)
        {
            await handler.ExecuteAsync(command);
        }
    }
}
