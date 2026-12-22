public class Solution {
    public List<List<int>> ThreeSum(int[] nums)
    {
        List<List<int>> returnList = new();
        Array.Sort(nums);
        int n = nums.Length;
        for(int i = 0; i < n - 2; i++)
        {
            if(i > 0 && nums[i] == nums[i - 1])
            {
               continue;
            }
            if(nums[i] + nums[n - 1] + nums[n - 2] < 0)
            {
                continue;
            }
            if(nums[i] + nums[i + 1] + nums[i + 2] > 0)
            {
                break;
            }
            int left = i + 1;
            int right = n - 1;
            while (left < right)
            {
                int total = nums[left] + nums[right] + nums[i];
                if(total > 0)
                {
                    right--;
                }
                else if(total < 0)
                {
                    left++;
                }
                else if(total == 0)
                {
                    returnList.Add(new List<int>(){nums[left], nums[i], nums[right]});
                    left++;
                    right--;
                    while (left < right && nums[left] == nums[left - 1])
                    {
                        left++;
                    }        

                    while (left < right && nums[right] == nums[right + 1])
                    {
                        right--;
                    }
                }
            }

        } 
        return returnList;
    }
}

