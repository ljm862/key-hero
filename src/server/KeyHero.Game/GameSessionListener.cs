using System.Text;
using System.Threading.Channels;
using KeyHero.Server;

namespace KeyHero.Game;

public class GameSessionListener : ISocketSessionListener
{
    private readonly ChannelWriter<string> _sink;

    public GameSessionListener(ChannelWriter<string> sink)
    {
        _sink = sink;
    }
    
    public Task OnConnectedAsync(ClientConnection session, CancellationToken ct)
    {
        ConnectionManager.Instance.NewConnection(session);
        return Task.CompletedTask;
    }

    public Task OnMessageAsync(ClientConnection session, ReadOnlyMemory<byte> payload, CancellationToken ct)
    {
        var message = Encoding.UTF8.GetString(payload.Span);
        _sink.TryWrite(message);
        return Task.CompletedTask;
    }

    public Task OnDisconnectedAsync(ClientConnection session, CancellationToken ct)
    {
        ConnectionManager.Instance.RemoveConnection(session);
        return Task.CompletedTask;
    }
}