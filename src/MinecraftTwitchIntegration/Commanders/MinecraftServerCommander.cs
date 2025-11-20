namespace MinecraftTwitchIntegration.Commanders;

using System.Net;
//using CoreRCON;
//using CoreRCON.Parsers.Standard;
using MinecraftRconNet;
using Microsoft.Extensions.Options;
using MinecraftTwitchIntegration.Options;
using Microsoft.EntityFrameworkCore;
using MinecraftTwitchIntegration.Data;

public class MinecraftServerCommander : IMinecraftServerCommander // TODO: disposable???
{
    //private RCON _rconClient;
    private MinecraftOptions _minecraftOptions;
    private IDbContextFactory<DataContext> _contextFactory;
    //private DataContext _dataContext;
    private Random _random;
    public MinecraftServerCommander(
        IDbContextFactory<DataContext> contextFactory,
        IOptions<MinecraftOptions> minecraftOptions//,
        //DataContext dataContext
        )
    {
        _contextFactory = contextFactory;
        _minecraftOptions = minecraftOptions.Value;
    //    _dataContext = dataContext;
        _random = new Random();
    //    _rconClient = new RCON(IPAddress.Parse(_minecraftOptions.Ip), _minecraftOptions.Port, "testtesttest");
     //   _rconClient.ConnectAsync().Wait();
    }
    public async Task SendCommandAsync(string command)
    {
        using (var rcon = RconClient.INSTANCE)
        {
            rcon.SetupStream(_minecraftOptions.Ip, _minecraftOptions.Port, _minecraftOptions.Password);
            rcon.SendMessage(RconMessageType.Command, command);
        }
        await Task.CompletedTask;
    }

    public async Task VaultCommandAsync(StreamType stream, string userId, string username)
    {
        var item = ChooseRandomItem();

        try
        {
            using var context = _contextFactory.CreateDbContext();
            var vaultSession = await context.VaultSessions.FirstOrDefaultAsync(v => v.IsOpen);
            if (vaultSession == null)
            {
                return;
            }

            await context.VaultRuns.AddAsync(
                new VaultRun
                {
                    VaultSessionId = vaultSession.Id,
                    PlayerId = userId,
                    PlayerName = username,
                    Item = item.Id
                });
            await context.SaveChangesAsync();
        }
        catch (Exception)
        {

        }

        using (var rcon = RconClient.INSTANCE)
        {
            rcon.SetupStream(_minecraftOptions.Ip, _minecraftOptions.Port, _minecraftOptions.Password);
            rcon.SendMessage(RconMessageType.Command, $"give {_minecraftOptions.Name} {item.Id} 1");
            rcon.SendMessage(RconMessageType.Command, $"say [{username}] gave you {item.Name}");
        }
        await Task.CompletedTask;
    }

    private MinecraftItem ChooseRandomItem()
    {
        var dec = _random.NextDouble();
        if (dec <= 0.5)
        {
            return _random.GetItems(_minecraftOptions.Loot[Rarity.Common].ToArray(), 1)[0];
        }

        if (dec <= 0.75)
        {
            return _random.GetItems(_minecraftOptions.Loot[Rarity.Uncommon].ToArray(), 1)[0];
        }

        if (dec <= 0.9)
        {
            return _random.GetItems(_minecraftOptions.Loot[Rarity.Rare].ToArray(), 1)[0];
        }

        if (dec <= 0.99)
        {
            return _random.GetItems(_minecraftOptions.Loot[Rarity.Epic].ToArray(), 1)[0];
        }

        return _random.GetItems(_minecraftOptions.Loot[Rarity.Legendary].ToArray(), 1)[0];
    }
}