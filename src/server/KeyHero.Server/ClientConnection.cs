using System.Threading.Channels;

namespace KeyHero.Server;

public record ClientConnection(Guid SessionId, string ConnectionId, Channel<byte[]> Outbound)
{
    public Guid SessionId = SessionId;
    public string ConnectionId = ConnectionId;
    public readonly Channel<byte[]> Outbound = Outbound;
}