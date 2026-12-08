namespace Music4LifeKaraokeSongbookApp.Client.Models;

public sealed record SongbookPage(IReadOnlyList<SongDb> Songs, int TotalItems);
