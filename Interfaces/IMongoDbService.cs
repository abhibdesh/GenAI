using MongoDB.Driver;

namespace GenAI.Interfaces
{
    public interface IMongoDbService
    {
        IMongoDatabase Database { get; }
    }
}
