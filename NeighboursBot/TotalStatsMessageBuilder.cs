namespace NeighboursBot
{
	public class TotalStatsMessageBuilder
	{
		internal string BuildMessage(List<Appeal> appeals)
		{
			var statusGrouped = appeals.GroupBy(x => x.Status!);

			var statusString = string.Join(Environment.NewLine, statusGrouped.Select(x => $"{x.Key}: {x.Count()}"));
			return @$"
Сводка по обращениям к УК

{statusString}";
		}
	}
}
