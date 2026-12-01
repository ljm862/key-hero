using System.Collections.Concurrent;

namespace KeyHero.Server;

public class ConnectionManager
{
    public static ConnectionManager Instance { get; } = new ConnectionManager();

    public readonly ConcurrentDictionary<Guid, ClientConnection> Connections = new ConcurrentDictionary<Guid, ClientConnection>();

    public bool NewConnection(ClientConnection clientConnection)
    {
        return Connections.TryAdd(clientConnection.SessionId, clientConnection);
    }
    
    public bool RemoveConnection(ClientConnection clientConnection)
    {
        return Connections.Remove(clientConnection.SessionId, out var _);
    }

    public bool TryGetConnection(Guid sessionId, out ClientConnection? clientConnection)
    {
        return Connections.TryGetValue(sessionId, out clientConnection);
    }

    public int GetConnectionCount()
    {
        return Connections.Count;
    }
}