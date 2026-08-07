public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> dict = new Dictionary<int, int>();
        for(int i = 0; i < nums.Length; i++)
        {
            int valueExist = target - nums[i];
            if(dict.TryGetValue(valueExist, out var index))
            {
                return new int[] {index, i};
            }
            dict[nums[i]] = i;
        }
        return new int[]{};
    }
}
