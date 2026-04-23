using System;
using System.Diagnostics;
using MongoDB.Bson;
using MongoDB.Driver;

public class MongoHandler
{
    public static MongoHandler Instance;
    private MongoClient mongoClient;
    private IMongoDatabase mongoDatabase;

    private const string MONGODB_CONNECTION = "mongodb://localhost:27017/";
    private const string MONGODB_NAME = "";

    public MongoHandler()
    {
        if(Instance == null)
            Instance = new MongoHandler();

        ConnectDatabase();
    }

    private void ConnectDatabase()
    {
        var settings = MongoClientSettings.FromConnectionString(MONGODB_CONNECTION);
        settings.ServerApi = new ServerApi(ServerApiVersion.V1);

        mongoClient = new MongoClient(settings);
        mongoDatabase = mongoClient.GetDatabase(MONGODB_NAME);

        try
        {
            var result = mongoDatabase.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public IMongoCollection<BsonDocument> GetCollection(string collectionName)
    {
        return mongoDatabase.GetCollection<BsonDocument>(collectionName);
    }
}