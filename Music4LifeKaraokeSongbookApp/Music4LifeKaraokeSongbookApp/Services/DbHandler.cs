using Microsoft.EntityFrameworkCore;
using Music4LifeKaraokeSongbookApp.Client.Models;
using Music4LifeKaraokeSongbookApp.Data;
using Music4LifeKaraokeSongbookApp.Services;

namespace M4LKaraokeSongbook.Services
{
    public class DbHandler(SongbookDbContext dbContext)
    {
        private readonly SongbookDbContext _dbContext = dbContext;

        public async Task<SongbookPage> GetSongsPageAsync(Language language, string? search, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var songs = _dbContext.Songs
                .Join(
                    _dbContext.Singers,
                    song => song.SingerId,
                    singer => singer.Id,
                    (song, singer) => new SongDb
                    {
                        Id = song.Id,
                        Name = song.Name,
                        SingerId = song.SingerId,
                        SingerName = singer.Name,
                        LanguageId = song.Language,
                        DateAdded = song.DateAdded
                    })
                .Where(song => song.LanguageId == language);

            songs = SongbookSearch.Apply(songs, search);
            var totalItems = await songs.CountAsync(cancellationToken);
            var pageItems = await songs
                .OrderBy(song => song.SingerName)
                .ThenBy(song => song.Name)
                .ThenBy(song => song.Id)
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new SongbookPage(pageItems, totalItems);
        }
    }
}
