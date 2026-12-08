using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Music4LifeKaraokeSongbookApp.Data;
using Music4LifeKaraokeSongbookApp.Services;
using M4LKaraokeSongbook.Services;

namespace Music4LifeKaraokeSongbookApp.Tests;

public sealed class SongbookQueryTests
{
    [Fact]
    public async Task SearchAndPagingAreAppliedBeforeReturningSongs()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        connection.CreateCollation(SongbookSearch.AccentInsensitiveCollation, (left, right) =>
            CultureInfo.InvariantCulture.CompareInfo.Compare(left, right, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace));

        var options = new DbContextOptionsBuilder<SongbookDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new SongbookDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.Singers.AddRange(
            new Singer { Id = 1, Name = "A Banda" },
            new Singer { Id = 2, Name = "Zed" });
        context.Songs.AddRange(
            new Song { Id = 1, Name = "Canção Um", SingerId = 1, Language = Language.Portuguese },
            new Song { Id = 2, Name = "Canção Dois", SingerId = 1, Language = Language.Portuguese },
            new Song { Id = 3, Name = "Other Song", SingerId = 2, Language = Language.English });
        await context.SaveChangesAsync();

        var handler = new DbHandler(context);
        var result = await handler.GetSongsPageAsync(Language.Portuguese, "can", page: 1, pageSize: 1);

        Assert.Equal(2, result.TotalItems);
        Assert.Collection(result.Songs, song => Assert.Equal("Canção Um", song.Name));
    }

    [Fact]
    public async Task SearchTreatsLikeWildcardsAsLiteralText()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        connection.CreateCollation(SongbookSearch.AccentInsensitiveCollation, (left, right) =>
            CultureInfo.InvariantCulture.CompareInfo.Compare(left, right, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace));

        var options = new DbContextOptionsBuilder<SongbookDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new SongbookDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.Singers.Add(new Singer { Id = 1, Name = "A Banda" });
        context.Songs.AddRange(
            new Song { Id = 1, Name = "100% Song", SingerId = 1, Language = Language.Portuguese },
            new Song { Id = 2, Name = "Regular Song", SingerId = 1, Language = Language.Portuguese });
        await context.SaveChangesAsync();

        var result = await new DbHandler(context).GetSongsPageAsync(Language.Portuguese, "%", page: 0, pageSize: 50);

        Assert.Equal(1, result.TotalItems);
        Assert.Collection(result.Songs, song => Assert.Equal("100% Song", song.Name));
    }
}
