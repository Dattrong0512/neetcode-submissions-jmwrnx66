public class Solution {
    public int SubarraySum(int[] nums, int k) {
        Dictionary<int, int> sumDict = new();
        sumDict.Add(0, 1);
        int prefix = 0, totalValue = 0, totalSubArr = 0;
        for(int i = 0; i < nums.Length; i++)
        {
            totalValue += nums[i];
            prefix = totalValue - k;
            if(sumDict.ContainsKey(prefix))
            {
                totalSubArr+= sumDict[prefix];
            }
            if(!sumDict.ContainsKey(totalValue))
            {
                sumDict.Add(totalValue, 1);
            }
            else
            {
                sumDict[totalValue]++;
            }
        }
        return totalSubArr;
    }
}