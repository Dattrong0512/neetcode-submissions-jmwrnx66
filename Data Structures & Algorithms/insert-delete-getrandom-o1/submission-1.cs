public class RandomizedSet {
    HashSet<int> _hash = new ();
    public RandomizedSet() {}
    
    public bool Insert(int val) {
        if(_hash.Contains(val))
        {
            return false;
        }
        _hash.Add(val);
        return true;
    }
    
    public bool Remove(int val)
    {
        if(_hash.Contains(val))
        {
            _hash.Remove(val);
            return true;
        }
        return false;
    }
    
    public int GetRandom()
    {
        int n = _hash.Count();
        if(n < 1)
        {
            return 0;
        }
        int element = _hash.ElementAt(Random.Shared.Next(n));
        return element;
    }
}

/**
 * Your RandomizedSet object will be instantiated and called as such:
 * RandomizedSet obj = new RandomizedSet();
 * bool param_1 = obj.Insert(val);
 * bool param_2 = obj.Remove(val);
 * int param_3 = obj.GetRandom();
 */