var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Temporary endpoint so we can check the server runs.
// Delete when the first real controller is added.
app.MapGet("/health", () => new { status = "ok", timeUtc = DateTime.UtcNow });

app.Run();
