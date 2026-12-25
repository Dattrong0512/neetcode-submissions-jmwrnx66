public class Solution {
    public int[] NextGreaterElement(int[] nums1, int[] nums2)
    {
        Stack<int> stack = new Stack<int>();
        Dictionary<int, int> map = new();
        for(int i = 0; i < nums2.Length; i++)
        {
            while(stack.Count > 0 && nums2[i] > stack.Peek())
            {
                map.Add(stack.Pop(), nums2[i]);
            }
            stack.Push(nums2[i]);
        }
        for(int i = 0; i < nums1.Length; i++)
        {
            nums1[i] = map.GetValueOrDefault(nums1[i], -1);
        }
        return nums1;
    }
}