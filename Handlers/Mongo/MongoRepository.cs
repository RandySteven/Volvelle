using System.Collections.Generic;

public interface MongoRepository<T>
{
    public T Find(string id);
    public T Update(string id, T updateRequest);
    public T Create(T createRequest);
    public T Kill(string id);
    public List<T> FindAll();
}