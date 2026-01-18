using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace NeighboursBot
{
	public class BotUpdateHandler : IUpdateHandler
	{
		private readonly AirtableClientFactory _airtableClientFactory;
		private readonly TotalStatsMessageBuilder _totalStatsMessageBuilder;

		public BotUpdateHandler(AirtableClientFactory airtableClientFactory, TotalStatsMessageBuilder totalStatsMessageBuilder)
		{
			_airtableClientFactory = airtableClientFactory;
			_totalStatsMessageBuilder = totalStatsMessageBuilder;
		}

		public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
		{
			return Task.CompletedTask;
		}

		public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
		{
			switch (update.Type)
			{
				case global::Telegram.Bot.Types.Enums.UpdateType.Message:
					{
						using var client = _airtableClientFactory.GetAppealsClient();
						var appeals = await client.GetAllAppeals();

						await botClient.SendMessage(update.Message.Chat.Id, _totalStatsMessageBuilder.BuildMessage(appeals), ParseMode.Markdown);
						break;
					}
			}
		}
	}
}
