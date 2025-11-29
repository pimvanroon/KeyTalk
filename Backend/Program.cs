using KeyTalk.Backend.Repositories;
using KeyTalk.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

// Register repositories
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<ICertificateRepository, InMemoryCertificateRepository>();

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configure Kestrel for HTTP/2 (required for gRPC)
builder.WebHost.ConfigureKestrel(options =>
{
    // Listen on all interfaces (0.0.0.0) to allow Docker networking
    options.ListenAnyIP(50051, listenOptions =>
    {
        listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<UsersService>();
app.MapGrpcService<CertificatesService>();

// Health check endpoint
app.MapGet("/", () => "KeyTalk gRPC Backend is running. Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();
