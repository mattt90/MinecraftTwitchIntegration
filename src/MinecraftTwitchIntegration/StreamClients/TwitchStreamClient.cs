namespace MinecraftTwitchIntegration.StreamClients;

using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MinecraftTwitchIntegration.Commanders;
using MinecraftTwitchIntegration.Data;
using MinecraftTwitchIntegration.Options;
using TwitchLib.Client;
using TwitchLib.Client.Enums;
using TwitchLib.Client.Events;
using TwitchLib.Client.Extensions;
using TwitchLib.Client.Models;
using TwitchLib.Communication.Clients;
using TwitchLib.Communication.Models;

public class TwitchStreamClient : IStreamClient, IHostedService
{
    private ConnectionCredentials _credentials;
    private ClientOptions _clientOptions;
    private TwitchClient _twitchClient;
    private TwitchOptions _twitchOptions;
    private IMinecraftServerCommander _minecraftServerCommander;
    private IDbContextFactory<DataContext> _contextFactory;
    public TwitchStreamClient(
        // TODO: Logger,
        IDbContextFactory<DataContext> contextFactory,
        IOptions<TwitchOptions> twitchOptions,
        IMinecraftServerCommander minecraftServerCommander)
    {
        // TODO: change to outh flow
        _twitchOptions = twitchOptions.Value;
        _minecraftServerCommander = minecraftServerCommander;
        _contextFactory = contextFactory;
        //https://github.com/titarenko/OAuth2/tree/master
        // TODO: https://github.com/Locxion/NanoTwitchLeafs/blob/main/Services/TwitchAuthService.cs
        // NEW FOLLOWERS https://github.com/TwitchLib/TwitchLib.Api/blob/05dddad945c0fce0bf53f1a25fb5e5764cd576d4/TwitchLib.Api/Services/FollowerService.cs#L13
        // https://github.com/TwitchLib/TwitchLib.EventSub.Websockets/blob/main/TwitchLib.EventSub.Websockets.Example/WebsocketHostedService.cs
        _credentials = new ConnectionCredentials(_twitchOptions.Username, _twitchOptions.AccessToken);
        _clientOptions =  new ClientOptions
        {
            MessagesAllowedInPeriod = 750,
            ThrottlingPeriod = TimeSpan.FromSeconds(30)
        };

        _twitchClient = new TwitchClient(new WebSocketClient(_clientOptions));
        _twitchClient.Initialize(_credentials, _twitchOptions.Channel);

        //_twitchClient.OnLog += Client_OnLog;
        //_twitchClient.OnJoinedChannel += Client_OnJoinedChannel;
        //_twitchClient.OnMessageReceived += Client_OnMessageReceived;
        _twitchClient.OnChatCommandReceived += Client_OnChatCommandReceived;
        //_twitchClient.OnWhisperReceived += Client_OnWhisperReceived;
        //_twitchClient.OnNewSubscriber += Client_OnNewSubscriber;
        //_twitchClient.OnConnected += Client_OnConnected;
    }

    private void Client_OnMessageReceived(object sender, OnMessageReceivedArgs e)
    {
        if (e.ChatMessage.Message.Contains("badword"))
        {
            _twitchClient.TimeoutUser(e.ChatMessage.Channel, e.ChatMessage.Username, TimeSpan.FromMinutes(30), "Bad word! 30 minute timeout!");
        }
    }

    private async void Client_OnChatCommandReceived(object sender, OnChatCommandReceivedArgs e)
    {
        using var context = _contextFactory.CreateDbContext();
        var vaultSession = await context.VaultSessions.FirstOrDefaultAsync(v => v.IsOpen);
        if (vaultSession == null)
        {
            return;
        }

        var vaultRun = await context.VaultRuns.FirstOrDefaultAsync(v => v.VaultSessionId == vaultSession.Id && v.PlayerId == e.Command.ChatMessage.UserId);
        if (vaultRun != null)
        {
            return;
        }
        if (e.Command.CommandText.Equals("vault"))
        {
            // TODO: probably just have the thing to do
            _minecraftServerCommander.VaultCommandAsync(StreamType.Twitch, e.Command.ChatMessage.UserId, e.Command.ChatMessage.Username).Wait();
            //_minecraftServerCommander.SendCommandAsync("give matttt90 minecraft:diamond 1").Wait();
        }
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        _twitchClient.Connect();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        _twitchClient.Disconnect();
    }
}