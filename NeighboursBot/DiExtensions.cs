using Telegram.Bot;

namespace NeighboursBot
{
	public static class DiExtensions
	{
		public static IServiceCollection AddTelegram(this IServiceCollection services)
		{
			var botToken = Environment.GetEnvironmentVariable("BOT_TOKEN") ?? throw new NullReferenceException("Bot Token empty");
			return services.AddSingleton(x => new TelegramBotClient(botToken))
				.AddSingleton<BotUpdateHandler>()
				.AddSingleton<BotInitializer>()
				.AddSingleton<TotalStatsMessageBuilder>();
		}

		public static IServiceCollection AddAirTable(this IServiceCollection services)
		{
			return services.AddSingleton<AirtableClientFactory>();
		}
	}
}
