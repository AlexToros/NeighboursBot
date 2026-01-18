namespace NeighboursBot
{
	public class TotalStatsMessageBuilder
	{
		internal string BuildMessage(List<Appeal> appeals)
		{
			var statusGrouped = appeals.GroupBy(x => x.Status!);

			var statusString = string.Join(Environment.NewLine,
				statusGrouped.Select(x =>
					GetStatusEmoji(x.Key) + $" *{x.Key}*: `{x.Count()}`"));

			var noReactionList = appeals
				.Where(x => x.Status == "Нет реакции")
				.OrderBy(x => x.Date ?? DateTime.MaxValue)
				.Select((x, i) =>
					$"`{i + 1}.` {x.Name} {GetDaysBadge((int)(DateTime.UtcNow - (x.Date ?? DateTime.UtcNow)).TotalDays, true)}");
			var listStr = string.Join(Environment.NewLine, noReactionList);

			var inProgress = appeals
				.Where(x => x.Status == "В работе")
				.OrderBy(x => x.Date ?? DateTime.MaxValue)
				.Select((x, i) =>
					$"`{i + 1}.` {x.Name} {GetDaysBadge((int)(DateTime.UtcNow - (x.Date ?? DateTime.UtcNow)).TotalDays, false)}");
			var inProgressStr = string.Join(Environment.NewLine, inProgress);

			return @$"
📊 *Сводка по обращениям к УК*

{statusString}

🚨 *Обращения без реакции* ({appeals.Count(x => x.Status == "Нет реакции")}):
{listStr}

🔄 *Обращения в работе* ({appeals.Count(x => x.Status == "В работе")}):
{inProgressStr}

📢 *Примечание:*
Если вы знаете о новых обращениях или уже решенных проблемах — дайте знать, обновим статистику.

#УК #обращения #статистика";
		}

		// Вспомогательные методы для форматирования
		private string GetStatusEmoji(string status)
		{
			return status switch
			{
				"В работе" => "🔄",
				"Исправлено" => "✅",
				"Закрыто, но не исправлено" => "⚠️",
				"Нет реакции" => "🚨",
				"Исправлено силами жителей" => "👨‍🔧",
				_ => "📋"
			};
		}

		private string GetDaysBadge(int days, bool isCritical = false)
		{
			if (isCritical)
			{
				if (days > 150) return $"`🔴 {days} дн.`";
				if (days > 90) return $"`🟠 {days} дн.`";
				return $"`🟡 {days} дн.`";
			}

			if (days > 150) return $"`🔴 {days} дн.`";
			if (days > 100) return $"`🟠 {days} дн.`";
			if (days > 60) return $"`🟡 {days} дн.`";
			return $"`🟢 {days} дн.`";
		}
	}
}
