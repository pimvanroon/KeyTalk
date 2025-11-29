using KeyTalk.Bridge;
using KeyTalk.Services;
using KeyTalk.Components;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add MudBlazor services
builder.Services.AddMudServices();

// Configure backend mode (Mock by default, can be changed to Grpc)
var backendMode = builder.Configuration["BackendMode"] ?? "Mock";

if (backendMode == "Mock")
{
    // Use mocked bridge (no real gRPC server needed)
    builder.Services.AddSingleton<IUserCertificateBridge, MockedUserCertificateBridge>();
}
else if (backendMode == "Grpc")
{
    // Use real gRPC bridge
    var grpcBackendUrl = builder.Configuration["GrpcBackendUrl"] ?? "http://localhost:50051";
    builder.Services.AddSingleton(provider =>
    {
        var channel = Grpc.Net.Client.GrpcChannel.ForAddress(grpcBackendUrl);
        return new UserServiceClientWrapper(channel);
    });
    builder.Services.AddSingleton(provider =>
    {
        var channel = Grpc.Net.Client.GrpcChannel.ForAddress(grpcBackendUrl);
        return new CertificateServiceClientWrapper(channel);
    });
    builder.Services.AddSingleton<IUserCertificateBridge, GrpcUserCertificateBridge>();
}
else
{
    throw new InvalidOperationException($"Unknown BackendMode: {backendMode}. Use 'Mock' or 'Grpc'.");
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

