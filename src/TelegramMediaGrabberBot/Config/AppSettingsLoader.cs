using CommunityToolkit.Diagnostics;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace TelegramMediaGrabberBot.Config;

public static class AppSettingsLoader
{
    public static AppSettings Load(IConfiguration configuration)
    {
        Guard.IsNotNull(configuration);

        TelegramBotConfig telegramBotConfig = new()
        {
            BotToken = configuration["TELEGRAM_BOT_TOKEN"],
            BotName = configuration["TELEGRAM_BOT_NAME"] ?? configuration["BotName"]
        };

        (string? blueSkyUserName, string? blueSkyPassword) = ReadCredentials(configuration,
            "BLUESKY_USERNAME", "BLUESKY_PASSWORD");

        return new AppSettings
        {
            TelegramBotConfig = telegramBotConfig,
            AllowedChatIds = ReadAllowedChatIds(configuration),
            InstagramMetadataHosts = configuration.GetSection("InstagramMetadataHosts").Get<List<string>>() ?? [],
            SupportedWebSites = configuration.GetSection("SupportedWebSites").Get<List<string>>() ?? [],
            HoursBetweenBackgroundTask = configuration.GetValue<int?>("HoursBetweenBackgroundTask"),
            BlueSkyAuth = blueSkyUserName is null
                ? null
                : new BlueSkyAuth { UserName = blueSkyUserName, Password = blueSkyPassword! }
        };
    }

    private static List<long> ReadAllowedChatIds(IConfiguration configuration)
    {
        string? rawAllowedChatIds = configuration["ALLOWED_CHAT_IDS"];
        if (string.IsNullOrWhiteSpace(rawAllowedChatIds))
        {
            return configuration.GetSection("AllowedChatIds").Get<List<long>>() ?? [];
        }

        List<long> chatIds = [];
        foreach (string entry in rawAllowedChatIds.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!long.TryParse(entry, NumberStyles.Integer, CultureInfo.InvariantCulture, out long chatId))
            {
                throw new InvalidOperationException(
                    $"Invalid chat ID '{entry}' in ALLOWED_CHAT_IDS. Expected a numeric Telegram chat ID.");
            }

            chatIds.Add(chatId);
        }

        return chatIds;
    }

    private static (string? UserName, string? Password) ReadCredentials(IConfiguration configuration,
        string userNameVariable, string passwordVariable)
    {
        string? userName = configuration[userNameVariable];
        string? password = configuration[passwordVariable];
        bool hasUserName = !string.IsNullOrWhiteSpace(userName);
        bool hasPassword = !string.IsNullOrWhiteSpace(password);
        if (hasUserName != hasPassword)
        {
            throw new InvalidOperationException(
                $"Both {userNameVariable} and {passwordVariable} must be provided together.");
        }

        return hasUserName ? (userName, password) : (null, null);
    }
}
