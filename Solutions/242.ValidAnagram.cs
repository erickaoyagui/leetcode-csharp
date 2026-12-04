using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class ValidAnagramSolution
    {
        public bool IsAnagram(string s, string t)
        {
            // Compares the lengths of the two strings. If they are not equal, they cannot be anagrams.
            if (s.Length != t.Length)
            {
                return false;
            }

            // Create a dictionary to count the occurrences of each character in the first string
            Dictionary<char, int> charCount = new Dictionary<char, int>();

            // Iterate through each character in the first string and count its occurrences
            foreach (char i in s)
            {
                if (charCount.ContainsKey(i))
                {
                    charCount[i]++;
                }
                else
                {
                    charCount[i] = 1;
                }
            }

            // Iterate through each character in the second string and decrement the count in the dictionary
            foreach (char i in t)
            {
                if (charCount.ContainsKey(i))
                {
                    charCount[i]--;
                    if (charCount[i] < 0)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            // Check if all counts are zero, meaning the strings are anagrams
            return charCount.Values.All(count => count == 0); 
        }
    }
}