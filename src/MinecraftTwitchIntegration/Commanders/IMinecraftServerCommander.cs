namespace MinecraftTwitchIntegration.Commanders;

using CoreRCON.Parsers.Standard;

public interface IMinecraftServerCommander
{
    //Task<Status> SendCommandAsync(string command);
    Task SendCommandAsync(string command);
    Task VaultCommandAsync(StreamType stream, string userId, string username = "");
}