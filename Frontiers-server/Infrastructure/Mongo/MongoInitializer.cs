using MongoDB.Bson;
using MongoDB.Driver;

namespace Frontiers_server.Infrastructure.Mongo;

public sealed class MongoInitializer : IHostedService
{
    private const int MaxAttempts = 5;
    private const string DatabaseName = "FrontiersDb";
    private static readonly string[] RequiredCollectionNames = ["MarkersCollection", "ZonesCollection"];
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    private readonly IMongoClient _client;
    private readonly IMongoDatabase _adminDatabase;
    private readonly ILogger<MongoInitializer> _logger;

    public MongoInitializer(IConfiguration configuration, ILogger<MongoInitializer> logger)
    {
        var connectionString = configuration.GetConnectionString("MongoDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'MongoDb' is not configured.");
        }

        _client = new MongoClient(connectionString);
        _adminDatabase = _client.GetDatabase("admin");
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            _logger.LogInformation(
                "Checking MongoDB availability (attempt {Attempt}/{MaxAttempts})...",
                attempt,
                MaxAttempts);

            try
            {
                await _adminDatabase.RunCommandAsync<BsonDocument>(
                    new BsonDocument("ping", 1),
                    cancellationToken: cancellationToken);

                _logger.LogInformation("MongoDB connection check succeeded.");
                break;
            }
            catch (MongoException exception) when (attempt < MaxAttempts)
            {
                _logger.LogWarning(
                    exception,
                    "MongoDB ping failed on attempt {Attempt}/{MaxAttempts}. Retrying in {RetryDelay}.",
                    attempt,
                    MaxAttempts,
                    RetryDelay);

                await Task.Delay(RetryDelay, cancellationToken);
            }
            catch (MongoException exception)
            {
                _logger.LogError(
                    exception,
                    "MongoDB is unavailable after {MaxAttempts} attempts. Server startup is stopping.",
                    MaxAttempts);

                throw new InvalidOperationException(
                    $"MongoDB connection check failed after {MaxAttempts} attempts.",
                    exception);
            }
        }

        await EnsureCollectionsAsync(cancellationToken);
    }

    private async Task EnsureCollectionsAsync(CancellationToken cancellationToken)
    {
        var database = _client.GetDatabase(DatabaseName);
        using var cursor = await database.ListCollectionNamesAsync(cancellationToken: cancellationToken);
        var existingCollectionNames = await cursor.ToListAsync(cancellationToken);

        foreach (var collectionName in RequiredCollectionNames)
        {
            if (existingCollectionNames.Contains(collectionName, StringComparer.Ordinal))
            {
                _logger.LogInformation(
                    "MongoDB collection '{CollectionName}' already exists in '{DatabaseName}'.",
                    collectionName,
                    DatabaseName);
                continue;
            }

            await database.CreateCollectionAsync(collectionName, cancellationToken: cancellationToken);
            _logger.LogInformation(
                "MongoDB collection '{CollectionName}' was created in '{DatabaseName}'.",
                collectionName,
                DatabaseName);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
