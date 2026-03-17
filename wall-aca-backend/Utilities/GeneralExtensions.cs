namespace wall_aca_backend.Utilities;

public static class GeneralExtensions
{
    public static string NormalizeUsername(this string username) =>
        username.Trim().ToLowerInvariant().Replace(" ", "_");
}