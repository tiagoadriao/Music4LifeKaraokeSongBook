using Microsoft.EntityFrameworkCore;
using Music4LifeKaraokeSongbookApp.Client.Models;

namespace Music4LifeKaraokeSongbookApp.Services;

public static class SongbookSearch
{
    public const string AccentInsensitiveCollation = "Latin1_General_100_CI_AI";

    public static IQueryable<SongDb> Apply(IQueryable<SongDb> songs, string? search)
    {
        var term = search?.Trim();
        if (string.IsNullOrEmpty(term))
            return songs;

        var pattern = $"%{EscapeLikePattern(term)}%";
        return songs.Where(song =>
            EF.Functions.Like(EF.Functions.Collate(song.Name, AccentInsensitiveCollation), pattern, "\\") ||
            EF.Functions.Like(EF.Functions.Collate(song.SingerName, AccentInsensitiveCollation), pattern, "\\"));
    }

    private static string EscapeLikePattern(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);
}
