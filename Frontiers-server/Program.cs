using Frontiers_server.Infrastructure.Mongo;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<IMongoClient>(services =>
{
    var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("MongoDb");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException("Connection string 'MongoDb' is not configured.");
    }

    return new MongoClient(connectionString);
});
builder.Services.AddSingleton<IMongoDatabase>(services =>
    services.GetRequiredService<IMongoClient>().GetDatabase(MongoInitializer.DatabaseName));
builder.Services.AddHostedService<MongoInitializer>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var allowedOrigins = new List<string>();
if (builder.Environment.IsDevelopment())
{
    allowedOrigins.Add("http://localhost:8080");
    allowedOrigins.Add("http://localhost:5173");
}

var clientOrigin = builder.Configuration["Cors:ClientOrigin"];
if (!string.IsNullOrWhiteSpace(clientOrigin))
{
    if (!Uri.TryCreate(clientOrigin, UriKind.Absolute, out var originUri)
        || (originUri.Scheme != Uri.UriSchemeHttp && originUri.Scheme != Uri.UriSchemeHttps)
        || !string.IsNullOrEmpty(originUri.UserInfo)
        || originUri.AbsolutePath != "/"
        || !string.IsNullOrEmpty(originUri.Query)
        || !string.IsNullOrEmpty(originUri.Fragment))
    {
        throw new InvalidOperationException("Cors:ClientOrigin must be an HTTP or HTTPS origin without a path, query, or fragment.");
    }

    allowedOrigins.Add(originUri.GetLeftPart(UriPartial.Authority));
}

builder.Services.AddCors(options => options.AddPolicy("Client", policy =>
    policy.WithOrigins(allowedOrigins.ToArray())
        .WithMethods("GET", "POST", "DELETE", "OPTIONS")
        .WithHeaders("Content-Type", "Accept")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Client");

app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

app.Run();
