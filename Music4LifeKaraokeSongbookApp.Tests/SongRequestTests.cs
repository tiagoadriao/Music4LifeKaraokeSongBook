using System.ComponentModel.DataAnnotations;
using Music4LifeKaraokeSongbookApp.Client.Models;
using Music4LifeKaraokeSongbookApp.Services;

namespace Music4LifeKaraokeSongbookApp.Tests;

public sealed class SongRequestTests
{
    [Fact]
    public void InputAtMaximumSongDescriptionLengthIsValid()
    {
        var input = new SongRequestInput
        {
            Name = "Ana",
            Message = new string('x', AskDJRequest.MaxSongDescriptionLength)
        };

        Assert.True(Validator.TryValidateObject(input, new ValidationContext(input), [] , validateAllProperties: true));
    }

    [Fact]
    public void InputBeyondMaximumSongDescriptionLengthIsInvalid()
    {
        var input = new SongRequestInput
        {
            Name = "Ana",
            Message = new string('x', AskDJRequest.MaxSongDescriptionLength + 1)
        };
        var errors = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SongRequestInput.Message)));
    }

    [Fact]
    public void ServerTimestampKeepsMaximumPayloadWithinLimit()
    {
        var timestamp = new DateTimeOffset(2026, 12, 8, 21, 0, 0, TimeSpan.Zero);
        var description = new string('x', AskDJRequest.MaxSongDescriptionLength);

        var message = SongRequestMessageBuilder.WithServerTimestamp(description, timestamp);

        Assert.Equal(AskDJRequest.MaxMessageLength, message.Length);
        Assert.EndsWith(" (2026-12-08 21:00:00)", message);
    }
}
