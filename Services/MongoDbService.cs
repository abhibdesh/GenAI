using GenAI.Configurations;
using GenAI.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GenAI.Services
{
    public class MongoDbService : IMongoDbService
    {
        public IMongoDatabase Database { get; }

        public MongoDbService(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);

            Database = client.GetDatabase(settings.Value.DatabaseName);
        }
    }
}
