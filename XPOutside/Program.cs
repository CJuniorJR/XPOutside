using Discord;
using Discord.WebSocket;

public class Program
{
    private static Task Log(LogMessage msg)
    {
        Console.WriteLine(msg.ToString());
        return Task.CompletedTask;
    }
    private static async Task Ready()
    {
        var guild = _client.GetGuild(249606711906795521);

        var pingCommand = new SlashCommandBuilder()
            .WithName("ping")
            .WithDescription("Responde pong");

        await guild.CreateApplicationCommandAsync(pingCommand.Build());
    }

    private static async Task HandleInteraction(SocketInteraction interaction)
    {
        if (interaction is SocketSlashCommand command)
        {
            if (command.Data.Name == "ping")
            {
                await command.RespondAsync("pong");
            }
        }
    }

    private static DiscordSocketClient _client;

    public static async Task Main()
    {
        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.Guilds
        });


        _client.Log += Log;
        _client.Ready += Ready;
        _client.InteractionCreated += HandleInteraction;

        //  You can assign your bot token to a string, and pass that in to connect.
        //  This is, however, insecure, particularly if you plan to have your code hosted in a public repository.
        var token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");

        // Some alternative options would be to keep your token in an Environment Variable or a standalone file.
        // var token = Environment.GetEnvironmentVariable("NameOfYourEnvironmentVariable");
        // var token = File.ReadAllText("token.txt");
        // var token = JsonConvert.DeserializeObject<AConfigurationClass>(File.ReadAllText("config.json")).Token;

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        // Block this task until the program is closed.
        await Task.Delay(-1);
    }
}
