public class Solution {
    public int FindMaxLength(int[] nums) {
       Dictionary<int, int> dictLength = new () {{0, -1}}; // Index 0 có total -1
        int total = 0;
        int maxLength = 0;
        for(int i = 0; i < nums.Length; i++)
        {
            total += nums[i] == 0 ? -1 : nums[i];
            if(dictLength.ContainsKey(total))
            {
                maxLength = Math.Max(maxLength, i - dictLength[total]);
            }
            else
            {
                dictLength.Add(total, i);
            }
        }
        return maxLength;
    }
}
