using System.Collections.Generic;

public interface Repository<T>
{
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
    T Get(int id);
    List<T> GetAll();
}