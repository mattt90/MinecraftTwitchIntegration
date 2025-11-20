namespace MinecraftTwitchIntegration.Options;

public class TwitchOptions
{
    public static string Key = "StreamSettings:Clients:Twitch";
    public string Channel { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}