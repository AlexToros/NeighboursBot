using AirtableApiClient;

namespace NeighboursBot
{
	public class AirtableClientFactory
	{
		private readonly string _apiKey;
		private readonly string _baseId;
		private readonly string _tableId;

		public AirtableClientFactory()
		{
			_apiKey = Environment.GetEnvironmentVariable("AIRTABLE_TOKEN") ?? throw new ArgumentNullException();
			_baseId = Environment.GetEnvironmentVariable("AIRTABLE_BASE_ID") ?? throw new ArgumentNullException();
			_tableId = Environment.GetEnvironmentVariable("AIRTABLE_TABLE_ID") ?? throw new ArgumentNullException();
		}
		public AppealsTableClient GetAppealsClient()
		{
			var db = new AirtableBase(_apiKey, _baseId);
			return new AppealsTableClient(db, _tableId);
		}
	}

	public class AppealsTableClient : IDisposable
	{
		private readonly AirtableBase _airtableBase;
		private readonly string _tableId;

		public AppealsTableClient(AirtableBase airtableBase, string tableId)
		{
			_airtableBase = airtableBase;
			_tableId = tableId;
		}

		public void Dispose()
		{
			_airtableBase.Dispose();
		}

		public async Task<List<Appeal>> GetAllAppeals()
		{
			var records = await _airtableBase.ListRecords<Appeal>(_tableId);
			return records.Records!.Where(x => x.Fields?.Status != null).Select(x => x.Fields!).ToList();
		}
	}

	public class Appeal 
	{
		public string? Name { get; set; }
		public string? Status { get; set; }
		public DateTime? Date { get; set; }
	}
}
