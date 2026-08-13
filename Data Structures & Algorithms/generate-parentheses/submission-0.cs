public class Solution 
{
    private List<string> _returnList = new List<string>(); 

    public List<string> GenerateParenthesis(int n)
    {
        BackTracking("", n, 0, 0);
        return _returnList;
    }

    public void BackTracking(string current, int n, int open, int close)
    {
        if(current.Length >= 2*n)
        {
            _returnList.Add(current);
        }
        if(open < n)
        {
            BackTracking(current + "(", n, open + 1, close);
        }

        if(close < open)
        {
            BackTracking(current + ")", n, open, close + 1);
        }
    }
}
