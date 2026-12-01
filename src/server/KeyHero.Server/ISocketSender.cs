namespace KeyHero.Server;

public interface ISocketSender
{
    bool TrySend(Guid sessionId, string payload);
    int Broadcast(string payload);
}