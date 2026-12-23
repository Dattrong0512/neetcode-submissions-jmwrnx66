public class Solution {
    public int MaxArea(int[] heights)
    {
        int highestCol = 0;
        int maxArea = 0;
        int left = 0;
        int right = heights.Length - 1;
        int leftValue = 0, rightValue = 0;
        while(left < right)
        {
            leftValue = heights[left];
            rightValue = heights[right];

            int height = leftValue < rightValue ? leftValue : rightValue;
            int width = right - left;
            int acreage = height * width;
            maxArea = acreage > maxArea ? acreage : maxArea;
            if(leftValue > highestCol || rightValue > highestCol)
            {
                highestCol = leftValue > rightValue ? leftValue : rightValue;
            }
            if(leftValue > rightValue)
            {
                right--;
            }
            else
            {
                left++;
            }
        }
        return maxArea;
    }
}
