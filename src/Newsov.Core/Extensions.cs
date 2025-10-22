namespace Newsov.Core;

internal static class Extensions
{
    public static void AddIfNotPresent(this IList<string> list, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        if (!list.Contains(value)) list.Add(value);
    }
}
