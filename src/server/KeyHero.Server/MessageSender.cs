using System.Text;

namespace KeyHero.Server;

public class MessageSender : ISocketSender
{
    public bool TrySend(Guid sessionId, byte[] payload)
    {
        Console.WriteLine($"Trying to send {payload}");
        return ConnectionManager.Instance.TryGetConnection(sessionId, out var clientConnection) 
               && clientConnection!.Outbound.Writer.TryWrite(payload);
    }

    public int Broadcast(string payload)
    {
        return Broadcast(Encoding.UTF8.GetBytes(payload));
    }

    public int Broadcast(byte[] payload)
    {
        var sent = 0;

        foreach (var c in ConnectionManager.Instance.Connections.Values)
        {
            if (c.Outbound.Writer.TryWrite(payload))
                sent++;
        }

        return sent;
    }
}