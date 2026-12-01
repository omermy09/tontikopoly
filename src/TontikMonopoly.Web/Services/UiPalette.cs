namespace TontikMonopoly.Web.Services;

public static class UiPalette
{
    private static readonly string[] Accents =
    {
        "#2563eb",
        "#dc2626",
        "#16a34a",
        "#d97706",
        "#7c3aed",
        "#0891b2"
    };

    public static string AccentAt(int index)
    {
        if (index < 0)
            index = 0;
        return Accents[index % Accents.Length];
    }
}
