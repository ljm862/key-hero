using System.Diagnostics;
using System.Text;
using System.Threading.Channels;
using Google.Protobuf;
using KeyHero.Proto;
using KeyHero.Server;

namespace KeyHero.Game;

public class GameLoop : BackgroundService
{
    private readonly ChannelReader<byte[]> _reader;
    private readonly ISocketSender _sender;
    
    private readonly LobbyStarter _lobby;
    
    private const double TICK_RATE_MILLIS = 1000/1f;

    public GameLoop(ChannelReader<byte[]> reader, ISocketSender sender)
    {
        _reader = reader;
        _sender = sender;
        _lobby = new LobbyStarter();
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sw = new Stopwatch();
        sw.Start();
        while (!stoppingToken.IsCancellationRequested)
        {
            sw.Restart();
            Console.WriteLine($"Tick: [{sw.ElapsedMilliseconds}ms]");
            while (_reader.TryRead(out var input))
                Process(input);
            
            var wait = Math.Max(TICK_RATE_MILLIS - sw.ElapsedMilliseconds, 1);
            var delay = TimeSpan.FromMilliseconds(wait);
            await Task.Delay(delay, stoppingToken);
        }
    }

    private void Process(byte[] input)
    {
        var message = GameMessage.Parser.ParseFrom(input);
        switch (message.PayloadCase)
        {
            case GameMessage.PayloadOneofCase.StartGame:
                var level = _lobby.StartGame();
                //_sender.Broadcast("Starting level");

                var messageProto = new GameMessage()
                {
                    LevelInfo = level.ToProto()
                };

                // Probably preallocate some message buffers and use those at some point
                _sender.Broadcast(messageProto.ToByteArray());
                break;
            default:
                Console.WriteLine($"Unknown message type: {message.PayloadCase}");
                break;
        }
    }
}