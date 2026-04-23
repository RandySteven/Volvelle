using System.Collections.Generic;

public class CacheImpl : Cache {

    public static CacheImpl Instance;

    private Dictionary<string, object> storageMap;
    private Dictionary<string, List<object>> collectionMap;

    public CacheImpl() {
        if(Instance == null) {
            Instance = new CacheImpl();
            Instance.storageMap = new Dictionary<string, object>();
            Instance.collectionMap = new Dictionary<string, List<object>>();
        }
    }

    public void Set(string key, object data) {
        Instance.storageMap[key] = data;
    }

    public object Get(string key) {
        return Instance.storageMap[key];
    }

    public List<object> GetAll(string key) {
        return Instance.collectionMap[key];
    }

    public void SetAll(string key, List<object> data) {
        Instance.collectionMap[key] = data;
    }
}