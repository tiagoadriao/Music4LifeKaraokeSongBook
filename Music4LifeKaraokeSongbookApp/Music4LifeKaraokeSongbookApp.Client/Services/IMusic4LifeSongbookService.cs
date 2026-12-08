using Music4LifeKaraokeSongbookApp.Client.Models;

namespace Music4LifeKaraokeSongbookApp.Client.Services
{
    public interface IMusic4LifeSongbookService
    {
        Task<SongbookPage> GetSongbookPageAsync(Language language, string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
