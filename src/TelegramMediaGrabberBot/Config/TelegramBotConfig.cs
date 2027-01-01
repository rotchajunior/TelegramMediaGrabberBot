namespace TelegramMediaGrabberBot.Config;

public record TelegramBotConfig
{
    public string? BotToken { get; set; }
    public string? BotName { get; set; }
}