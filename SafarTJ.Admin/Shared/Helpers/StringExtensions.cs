namespace SafarTJ.Admin.Shared.Helpers;

public static class StringExtensions
{
    public static string FirstCharToUpper(this string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
}
