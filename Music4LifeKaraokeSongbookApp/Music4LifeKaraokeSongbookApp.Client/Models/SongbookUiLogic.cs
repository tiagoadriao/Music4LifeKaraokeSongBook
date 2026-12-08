public static class SongbookUiLogic
{
    public static string GetLanguageName(Language language) => language switch
    {
        Language.Portuguese => "Português",
        Language.Brazilian => "Brasileiro",
        Language.African => "Africano",
        Language.Spanish => "Espanhol",
        Language.Italian => "Italiano",
        Language.French => "Francês",
        Language.German => "Alemão",
        Language.English => "Inglês",
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported language.")
    };

    public static (int First, int Last) GetPageRange(int currentPage, int rowsPerPage, int totalItems)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(currentPage);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rowsPerPage);
        ArgumentOutOfRangeException.ThrowIfNegative(totalItems);

        var firstItemIndex = (long)currentPage * rowsPerPage;
        if (firstItemIndex >= totalItems)
            return (0, 0);

        return ((int)firstItemIndex + 1, (int)Math.Min(firstItemIndex + rowsPerPage, totalItems));
    }

    public static bool IsPreviousPageDisabled(int? currentPage) => currentPage is null or 0;

    public static bool IsNextPageDisabled(int? currentPage, int? rowsPerPage, int? totalItems)
    {
        if (currentPage is null || rowsPerPage is null || totalItems is null || rowsPerPage <= 0)
            return true;

        return ((long)currentPage.Value + 1) * rowsPerPage.Value >= totalItems.Value;
    }
}
