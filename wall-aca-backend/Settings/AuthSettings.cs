namespace wall_aca_backend.Settings;

public class AuthSettings
{
    public string Type { get; set; } = AuthTypes.CustomToken;
}

public static class AuthTypes
{
    public const string CustomToken = "CustomToken";
    public const string Jwt = "Jwt";
}