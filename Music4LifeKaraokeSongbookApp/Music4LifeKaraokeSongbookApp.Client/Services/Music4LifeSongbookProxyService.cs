using System.Net.Http.Json;
using Music4LifeKaraokeSongbookApp.Client.Models;

namespace Music4LifeKaraokeSongbookApp.Client.Services
{
	public class Music4LifeSongbookProxyService(HttpClient client) : IMusic4LifeSongbookService
	{
		public async Task<SongbookPage> GetSongbookPageAsync(Language language, string? search, int page, int pageSize, CancellationToken cancellationToken = default)
		{
			var uri = $"/api/songbook?language={(int)language}&search={Uri.EscapeDataString(search ?? string.Empty)}&page={page}&pageSize={pageSize}";
			return await client.GetFromJsonAsync<SongbookPage>(uri, cancellationToken)
				?? throw new InvalidOperationException("The songbook service returned an empty response.");
		}
	}
}
