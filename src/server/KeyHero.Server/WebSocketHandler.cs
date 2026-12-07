using System.Net.WebSockets;
using System.Text;
using System.Threading.Channels;
using Microsoft.AspNetCore.Http;

namespace KeyHero.Server;

public class WebSocketHandler
{
    private readonly ISocketSessionListener _listener;
    private readonly ISocketSender _sender;

    public WebSocketHandler(ISocketSessionListener listener, ISocketSender sender)
    {
        _listener = listener;
        _sender = sender;
    }

    public async Task HandleAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = 400;
            return;
        }

        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        var channel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleReader = true });
        var client = new ClientConnection(Guid.NewGuid(), context.Connection.Id, channel);
        var sendTask = SendLoopAsync(webSocket, channel.Reader, context.RequestAborted);
        try
        {
            await _listener.OnConnectedAsync(client, context.RequestAborted);
            Console.WriteLine($"Client Connected: {context.Connection.Id}");

            _sender.TrySend(client.SessionId,
                Encoding.UTF8.GetBytes($"You are connection [{ConnectionManager.Instance.GetConnectionCount()}]."));

            var buffer = new byte[1024];
            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    context.RequestAborted
                );

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    break;
                }

                if (result.MessageType != WebSocketMessageType.Binary)
                    continue;

                var payload = new ReadOnlyMemory<byte>(buffer, 0, result.Count);
                await _listener.OnMessageAsync(client, payload, context.RequestAborted);
            }
        }
        catch (WebSocketException ex)
        {
            Console.WriteLine($"WebSocket disconnected: {ex.Message}");
        }
        finally
        {
            channel.Writer.Complete();

            try
            {
                await sendTask;
            }
            catch (WebSocketException ex)
            {
                // It's already dead.
            }

            await webSocket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Connection closed",
                CancellationToken.None
            );

            await _listener.OnDisconnectedAsync(client, context.RequestAborted);
            Console.WriteLine("Client Disconnected");
        }
    }

    public async Task SendLoopAsync(WebSocket socket, ChannelReader<byte[]> reader, CancellationToken ct)
    {
        while (await reader.WaitToReadAsync(ct))
        while (reader.TryRead(out var message))
            await socket.SendAsync(message, WebSocketMessageType.Binary, true, ct);
    }
}