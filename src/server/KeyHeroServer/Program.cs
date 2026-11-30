using System.Net.WebSockets;
using KeyHeroServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddTransient<WebSocketHandler>(); // Creates a new one every connection. Needs to be managed eventually.

var app = builder.Build();

app.UseWebSockets();

app.Map("/connect", async context =>
{
    var handler = context.RequestServices.GetRequiredService<WebSocketHandler>();
    await handler.HandleAsync(context);
});

app.Run();