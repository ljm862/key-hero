namespace KeyHero.Server;

public interface ISocketSender
{
    bool TrySend(Guid sessionId, byte[] payload);
    int Broadcast(string payload);
    int Broadcast(byte[] payload);
}