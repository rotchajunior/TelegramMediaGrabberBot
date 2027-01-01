using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TelegramMediaGrabberBot.Config;

namespace TelegramMediaGrabberBot.Telegram.Abstract;

/// <summary>
///     An abstract class to compose Receiver Service and Update Handler classes
/// </summary>
/// <typeparam name="TUpdateHandler">Update Handler to use in Update Receiver</typeparam>
public abstract class ReceiverServiceBase<TUpdateHandler>(
    ITelegramBotClient botClient,
    TUpdateHandler updateHandler,
    ILogger<ReceiverServiceBase<TUpdateHandler>> logger,
    AppSettings appSettings) : IReceiverService
    where TUpdateHandler : IUpdateHandler
{
    private readonly ITelegramBotClient _botClient = botClient;
    private readonly ILogger<ReceiverServiceBase<TUpdateHandler>> _logger = logger;
    private readonly IUpdateHandler _updateHandlers = updateHandler;
    private readonly string? _botName = appSettings.TelegramBotConfig?.BotName;

    /// <summary>
    ///     Start to service Updates with provided Update Handler class
    /// </summary>
    /// <param name="stoppingToken"></param>
    /// <returns></returns>
    public async Task ReceiveAsync(CancellationToken stoppingToken)
    {
        ReceiverOptions receiverOptions = new()
        {
            AllowedUpdates = [UpdateType.Message, UpdateType.MyChatMember],
            DropPendingUpdates = true
        };

        await SyncBotNameAsync(stoppingToken);

        User me = await _botClient.GetMe(stoppingToken);
        _logger.LogInformation("Started receiving Telegram updates for bot {BotName}", me.Username ?? "unknown");

        await _botClient.ReceiveAsync(_updateHandlers, receiverOptions, stoppingToken);
    }

    private async Task SyncBotNameAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(_botName))
        {
            return;
        }

        try
        {
            BotName currentName = await _botClient.GetMyName(cancellationToken: stoppingToken);
            if (!string.Equals(currentName.Name, _botName, StringComparison.Ordinal))
            {
                await _botClient.SetMyName(name: _botName, cancellationToken: stoppingToken);
                _logger.LogInformation("Updated Telegram bot display name to {BotName}", _botName);
            }
        }
        catch (Exception exception) when (
            exception is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
        {
            _logger.LogWarning(exception, "Failed to update Telegram bot display name to {BotName}", _botName);
        }
    }
}