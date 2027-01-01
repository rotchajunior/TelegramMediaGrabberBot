using Telegram.Bot;
using TelegramMediaGrabberBot.Config;
using TelegramMediaGrabberBot.Telegram.Abstract;

namespace TelegramMediaGrabberBot.Telegram;

// Compose Receiver and UpdateHandler implementation
public class TelegramReceiverService(
    ITelegramBotClient botClient,
    TelegramUpdateHandler updateHandler,
    ILogger<ReceiverServiceBase<TelegramUpdateHandler>> logger,
    AppSettings appSettings)
    : ReceiverServiceBase<TelegramUpdateHandler>(botClient, updateHandler, logger, appSettings)
{
}