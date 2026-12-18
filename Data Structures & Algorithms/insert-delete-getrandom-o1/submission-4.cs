public class RandomizedSet {

    public Dictionary<int, int> _map = new();
    public List<int> _list = new();
    int count = 0;
    public RandomizedSet() {}
    
    public bool Insert(int val)
    {
        if(_map.ContainsKey(val))
        {
            return false;
        }
        _map.Add(val,count);
        _list.Add(val);
        count ++;
        return true;
    }
    
    public bool Remove(int val)
    {
        if(!_map.ContainsKey(val))
        {
            return false;
        }
        int _indexMap = _map[val]; // 0
        int _valueList = _list[_indexMap];// 20
        int _finalIndexList = _list.Count() - 1;
        _list[_indexMap] = _list[_finalIndexList];
        _map[_list[_indexMap]] = _indexMap;
        _list.RemoveAt(_finalIndexList);
        _map.Remove(val);
        count--;
        return true;
    }

    public int GetRandom()
    {
        return _list[Random.Shared.Next(_list.Count())];
    }
}

/**
 * Your RandomizedSet object will be instantiated and called as such:
 * RandomizedSet obj = new RandomizedSet();
 * bool param_1 = obj.Insert(val);
 * bool param_2 = obj.Remove(val);
 * int param_3 = obj.GetRandom();
 */