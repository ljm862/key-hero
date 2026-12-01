namespace KeyHero.Server;

public interface ISocketSessionListener
{
    Task OnConnectedAsync(ClientConnection session, CancellationToken ct);
    Task OnMessageAsync(ClientConnection session, ReadOnlyMemory<byte> payload, CancellationToken ct);
    Task OnDisconnectedAsync(ClientConnection session, CancellationToken ct);
}