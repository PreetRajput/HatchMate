using MongoDB.Bson;
using MongoDB.Driver;
using System.Security.Authentication;

namespace WebApplication1.services
{
    public class MongoDBService
    {

        private readonly IMongoDatabase _database;
        public MongoDBService(IConfiguration config, ILogger<MongoDBService> logger)
        {
            var connectionUri = config.GetConnectionString("MongoDb");
            var databaseName = config["MongoDbName"];
            if (string.IsNullOrWhiteSpace(connectionUri))
            {
                throw new InvalidOperationException("MongoDb connection string is not configured. Check your connection string in appsettings or environment variables.");
            }

            var settings = MongoClientSettings.FromConnectionString(connectionUri);

            // Use the Stable Server API (if required by your deployment)
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            // Force TLS 1.2 (helps when remote host requires TLS and prevents protocol negotiation issues)
            settings.SslSettings = new SslSettings
            {
                EnabledSslProtocols = SslProtocols.Tls12
            };

            // Make server selection timeout explicit so failures surface faster during development
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(15);
            settings.ConnectTimeout = TimeSpan.FromSeconds(10);

            var client = new MongoClient(settings);

            _database = client.GetDatabase(databaseName);
            _database.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
            logger.LogInformation("Connected to MongoDB database {DatabaseName}.", databaseName);
        }
        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }

        public async Task PingAsync(CancellationToken cancellationToken = default)
        {
            await _database.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1),
                cancellationToken: cancellationToken);
        }

    }
}
