using System.Net.Http.Json;
using System.Text.Json;
using Music4LifeKaraokeSongbookApp.Client.Models;

namespace Music4LifeKaraokeSongbookApp.Client.Services
{
	public class Music4LifeSongbookProxyService(HttpClient client, ILogger<Music4LifeSongbookProxyService> logger) : IMusic4LifeSongbookService
	{
		public async Task<SongbookPage> GetSongbookPageAsync(Language language, string? search, int page, int pageSize, CancellationToken cancellationToken = default)
		{
			var uri = $"/api/songbook?language={(int)language}&search={Uri.EscapeDataString(search ?? string.Empty)}&page={page}&pageSize={pageSize}";

			try
			{
				var result = await client.GetFromJsonAsync<SongbookPage>(uri, cancellationToken);
				if (result is null)
				{
					logger.LogError("The songbook API returned an empty response for page {Page} and language {Language}.", page, language);
					throw new InvalidOperationException("The songbook service returned an empty response.");
				}

				return result;
			}
			catch (HttpRequestException ex)
			{
				logger.LogError(ex, "Unable to load songbook page {Page} for language {Language}.", page, language);
				throw;
			}
			catch (JsonException ex)
			{
				logger.LogError(ex, "The songbook API returned invalid data for page {Page} and language {Language}.", page, language);
				throw;
			}
			catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
			{
				logger.LogError(ex, "Loading songbook page {Page} for language {Language} timed out.", page, language);
				throw;
			}
		}
	}
}
