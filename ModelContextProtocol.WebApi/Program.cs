using ModelContextProtocol.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<WeatherService>();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();



app.MapGet("/", () => "Hello World!");

app.MapMcp("/mcp");



app.Run();
