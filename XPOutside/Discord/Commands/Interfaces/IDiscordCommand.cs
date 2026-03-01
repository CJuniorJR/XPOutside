using Discord.WebSocket;

namespace XPOutside.Discord.Commands.Interfaces;

public interface IDiscordCommand
{
    string Name { get; }

    Task RegisterAsync(SocketGuild guild);

    Task ExecuteAsync(SocketSlashCommand command);
}
