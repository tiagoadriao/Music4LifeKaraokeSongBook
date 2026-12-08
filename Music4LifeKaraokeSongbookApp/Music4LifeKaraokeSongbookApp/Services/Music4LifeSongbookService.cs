
using M4LKaraokeSongbook.Services;
using Music4LifeKaraokeSongbookApp.Client.Models;
using Music4LifeKaraokeSongbookApp.Client.Services;

namespace Music4LifeKaraokeSongbookApp.Services
{
    public class Music4LifeSongbookService(DbHandler dbHandler) : IMusic4LifeSongbookService
    {
        public Task<SongbookPage> GetSongbookPageAsync(Language language, string? search, int page, int pageSize, CancellationToken cancellationToken = default) =>
            dbHandler.GetSongsPageAsync(language, search, page, pageSize, cancellationToken);
    }
}
