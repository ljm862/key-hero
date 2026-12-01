using System.Threading.Channels;

namespace KeyHero.Server;

public record ClientConnection(Guid SessionId, string ConnectionId, Channel<string> Outbound)
{
    public Guid SessionId = SessionId;
    public string ConnectionId = ConnectionId;
    public readonly Channel<string> Outbound = Outbound;
}