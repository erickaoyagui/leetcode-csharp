using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class PalindromeNumberSolution
    {
        public bool IsPalindrome(int x)
        {
            // Check if the number is negative
            if (x < 0) return false;

            // Convert the number to a string
            string numberString = x.ToString();

            // Check if the string is a palindrome by comparing characters from the start and end
            for (int i = 0; i < numberString.Length / 2; i++)
            {
                int j = numberString.Length - 1 - i;
                //Console.WriteLine("i: " + i + " - " + numberString[i]);
                //Console.WriteLine("j: " + j + " - " + numberString[j]);
                if (numberString[i] != numberString[j])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
