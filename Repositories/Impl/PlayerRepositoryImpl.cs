using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;

public class PlayerRepositoryImpl : PlayerRepository
{
    private MongoHandler mongoHandler;
    private IMongoCollection<BsonDocument>  collection;

    public PlayerRepositoryImpl()
    {
        mongoHandler = MongoHandler.Instance;
        collection = mongoHandler.GetCollection("player");
    }

    public Player Create(Player createRequest)
    {
        var playerDoc = new BsonDocument{};
        collection.InsertOne(playerDoc, null);
        return createRequest;
    }

    public Player Find(string id)
    {
        throw new System.NotImplementedException();
    }

    public List<Player> FindAll()
    {
        throw new System.NotImplementedException();
    }

    public Player Kill(string id)
    {
        throw new System.NotImplementedException();
    }

    public Player Update(string id, Player updateRequest)
    {
        throw new System.NotImplementedException();
    }
}