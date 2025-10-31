using MCP.Server.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

builder.Services.AddHttpClient(nameof(TelegramTools), cfg =>
{
    cfg.BaseAddress = new Uri("https://api.telegram.org/bot" + builder.Configuration["BotToken"] + "/");
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
