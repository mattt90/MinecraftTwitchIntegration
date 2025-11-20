namespace MinecraftTwitchIntegration.Options;

public class MinecraftOptions
{
    public static string Key = "MinecraftSettings";
    public string Name { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public ushort Port { get; set; }
    public Dictionary<Rarity, List<MinecraftItem>> Loot { get; set; } = new();
}