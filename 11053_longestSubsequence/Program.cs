using System;
using System.Linq;

namespace _11053_longestSubsequence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Int32 n = Int32.Parse(Console.ReadLine());
            Int32[] arr = new Int32[n + 1];
            arr[0] = 0;

            String[] str = Console.ReadLine().Split();

            for(Int32 i = 1; i <= n; i++)
                arr[i] = Int32.Parse(str[i - 1]);

            Int32[] dp = new Int32[n + 1];
            dp[0] = 0;

            for(Int32 i = 1; i <= n; i++)
            {
                dp[i] = 1;

                for(Int32 j = 0; j < i; j++)
                {
                    if (arr[j] < arr[i])
                        dp[i] = Math.Max(dp[i], dp[j] + 1);
                }
            }

            Console.WriteLine(dp.Max());
        }
    }
}
