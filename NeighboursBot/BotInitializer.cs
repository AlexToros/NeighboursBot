using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace NeighboursBot
{
	public class BotInitializer
	{
		private readonly TelegramBotClient _client;
		private readonly BotUpdateHandler _updateHandler;
		private readonly UpdateType[] _updateTypes = new[] { UpdateType.CallbackQuery, UpdateType.Message, UpdateType.InlineQuery, UpdateType.ChosenInlineResult };

		public BotInitializer(TelegramBotClient botClient, BotUpdateHandler updateHandler)
		{
			_client = botClient;
			_updateHandler = updateHandler;
		}

		public Task Init(CancellationToken applicationStopping)
		{
			_client.StartReceiving(_updateHandler, new ReceiverOptions { AllowedUpdates = _updateTypes, DropPendingUpdates = true }, applicationStopping);
			return Task.CompletedTask;
		}
	}
}
