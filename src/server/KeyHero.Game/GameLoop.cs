using System.Diagnostics;
using System.Threading.Channels;
using KeyHero.Server;

namespace KeyHero.Game;

public class GameLoop : BackgroundService
{
    private readonly ChannelReader<string> _reader;
    private readonly ISocketSender _sender;
    
    private const double TICK_RATE_MILLIS = 1000/1f;

    public GameLoop(ChannelReader<string> reader, ISocketSender sender)
    {
        _reader = reader;
        _sender = sender;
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

    private void Process(string input)
    {
        Console.WriteLine($"Msg: {input}");
        _sender.Broadcast($"Server Received: {input}");
    }
}