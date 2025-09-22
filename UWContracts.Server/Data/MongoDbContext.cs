using MongoDB.Driver;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoClient client)
    {
        try
        {
            _database = client.GetDatabase("CBG");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error connecting to MongoDB: {ex.Message}");
            throw;
        }
    }

    public IMongoCollection<ChangeLog> ChangeLog => _database.GetCollection<ChangeLog>("User");

    public void Initialize()
    {
        try
        {
            // Create an index
            ChangeLog.Indexes.CreateOne(new CreateIndexModel<ChangeLog>(Builders<ChangeLog>.IndexKeys.Ascending(u => u.ID)));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating indexes: {ex.Message}");
            throw;
        }
    }
}