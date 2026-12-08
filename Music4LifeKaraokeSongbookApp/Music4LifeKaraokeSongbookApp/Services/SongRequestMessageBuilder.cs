using Music4LifeKaraokeSongbookApp.Client.Models;

namespace Music4LifeKaraokeSongbookApp.Services;

public static class SongRequestMessageBuilder
{
    public static string WithServerTimestamp(string songDescription, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(songDescription);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(songDescription.Length, AskDJRequest.MaxSongDescriptionLength);

        var suffix = $" ({timestamp:yyyy-MM-dd HH:mm:ss})";
        return songDescription + suffix;
    }
}
