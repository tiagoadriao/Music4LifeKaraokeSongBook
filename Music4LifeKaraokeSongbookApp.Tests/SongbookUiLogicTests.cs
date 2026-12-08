namespace Music4LifeKaraokeSongbookApp.Tests;

public sealed class SongbookUiLogicTests
{
    [Fact]
    public void GetPageRangeReturnsZeroesForEmptyAndOutOfRangePages()
    {
        Assert.Equal((0, 0), SongbookUiLogic.GetPageRange(0, 50, 0));
        Assert.Equal((0, 0), SongbookUiLogic.GetPageRange(2, 50, 77));
    }

    [Fact]
    public void GetPageRangeHandlesLastPartialPage()
    {
        Assert.Equal((51, 77), SongbookUiLogic.GetPageRange(1, 50, 77));
    }

    [Fact]
    public void PaginationButtonsDisableForMissingTableAndLastPage()
    {
        Assert.True(SongbookUiLogic.IsPreviousPageDisabled(null));
        Assert.True(SongbookUiLogic.IsNextPageDisabled(null, 50, 100));
        Assert.True(SongbookUiLogic.IsNextPageDisabled(1, 50, 100));
        Assert.False(SongbookUiLogic.IsNextPageDisabled(0, 50, 100));
    }

    [Fact]
    public void ForwardButtonCalculationDoesNotOverflow()
    {
        Assert.True(SongbookUiLogic.IsNextPageDisabled(1, int.MaxValue, int.MaxValue));
    }

    [Fact]
    public void LanguageNamesAreMappedAndUnknownValuesAreRejected()
    {
        Assert.Equal("Português", SongbookUiLogic.GetLanguageName(Language.Portuguese));
        Assert.Throws<ArgumentOutOfRangeException>(() => SongbookUiLogic.GetLanguageName((Language)0));
    }
}
