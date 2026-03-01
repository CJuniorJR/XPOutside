using Discord;
using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using XPOutside.Discord.Commands;
using XPOutside.Discord.Commands.Interfaces;
using XPOutside.Infrastructure;

namespace XPOutside.Discord;

public class Bot
{
    private DiscordSocketClient _client;
    private AppDbContext _context;
    private CommandRegistry _registry;

    public async Task StartAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=xpoutside.db")
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.Guilds
        });

        _registry = new CommandRegistry(new List<IDiscordCommand>
        {
            new TaskCommand(_context),
            new ProfileCommand(_context),
        });

        _client.Log += Log;
        _client.Ready += Ready;
        _client.InteractionCreated += OnInteractionCreated;

        var token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        await Task.Delay(-1);
    }

    private Task Log(LogMessage msg)
    {
        Console.WriteLine($"[{msg.Severity}] {msg.Source}: {msg.Message}");
        return Task.CompletedTask;
    }

    private async Task Ready()
    {
        await _registry.RegisterAllAsync(_client.Guilds.First());

        Console.WriteLine("Bot online.");
        return;
    }

    private async Task OnInteractionCreated(SocketInteraction interaction)
    {
        if (interaction is SocketSlashCommand slashCommand)
        {
            await _registry.HandleAsync(slashCommand);
        }
    }
}
