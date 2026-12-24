var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapReverseProxy();

app.MapGet("/health", () => Results.Ok(new
{
    service = "Signoff Gateway",
    status = "Healthy"
}));

app.Run();
