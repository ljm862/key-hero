using System.Net.WebSockets;
using System.Text;

namespace KeyHeroServer;

public class WebSocketHandler
{
    public async Task HandleAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = 400;
            return;
        }
        
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        var buffer = new byte[1024];
        Console.WriteLine($"Client Connected");
        
        try
        {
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

                if (result.MessageType != WebSocketMessageType.Text)
                    continue;

                var message = Encoding.UTF8.GetString(
                    buffer, 0, result.Count
                );

                Console.WriteLine($"Received: {message}");

                var response = Encoding.UTF8.GetBytes(
                    $"Server received: {message}"
                );

                await webSocket.SendAsync(
                    new ArraySegment<byte>(response),
                    WebSocketMessageType.Text,
                    true,
                    context.RequestAborted
                );
            }
        }
        catch (WebSocketException ex)
        {
            Console.WriteLine($"WebSocket disconnected: {ex.Message}");
        }
        finally
        {
            await webSocket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Connection closed",
                CancellationToken.None
            );
        }

        Console.WriteLine("Client Disconnected");
    }    
}