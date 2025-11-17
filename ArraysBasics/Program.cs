using System;

class Program
{
    static int Find(int[] nums, int target)
    {
        if (nums == null || nums.Length == 0) return -1;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == target) return i;
        }

        return -1;
    }

    static int Max(int[] nums)
    {
        if (nums == null || nums.Length == 0) return -1;

        // Keep track of Max
        int max = 0;

        // test input
        // 1, 5, 2, 3, 19

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > max)
            {
                max = nums[i];
            }
        }

        return max;

    }


    static void Main(string[] args)
    {
        int[] nums = { 1, 3, 5, 9, 7, 5, 3, 10};
        //int index = Find(nums, target);
        int max = Max(nums);

        //Console.WriteLine($"Index of {target}: {index}");
        Console.WriteLine($"Max of nums array is {max}");
    }
}
