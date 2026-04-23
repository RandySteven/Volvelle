using System.Collections.Generic;

public interface Cache {
    public List<object> GetAll(string key);
    public object Get(string key);
    public void Set(string key, object data);
    public void SetAll(string key, List<object> data);
}