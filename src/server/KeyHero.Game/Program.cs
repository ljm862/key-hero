using System.Threading.Channels;
using KeyHero.Game;
using KeyHero.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddTransient<WebSocketHandler>(); // Creates a new one every connection. Needs to be managed eventually.


var inputs = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });

builder.Services.AddSingleton(inputs.Writer);
builder.Services.AddSingleton(inputs.Reader);
builder.Services.AddSingleton<ISocketSessionListener, GameSessionListener>();
builder.Services.AddSingleton<ISocketSender, MessageSender>();

builder.Services.AddHostedService<GameLoop>();

var app = builder.Build();

app.UseWebSockets();

app.Map("/connect", async context =>
{
    var handler = context.RequestServices.GetRequiredService<WebSocketHandler>();
    await handler.HandleAsync(context);
});

app.Run();
