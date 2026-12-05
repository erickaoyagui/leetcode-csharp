using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class LongestSubstringWithoutRepeatingCharsSolution
    {
        public int LengthOfLongestSubstring(string s)
        {
            int maxLength = 0;

            // Iterate through the string and use a HashSet to track unique characters
            for (int i = 0; i < s.Length; i++)
            {
                // HashSet to store unique characters in the current substring
                HashSet<char> set = new HashSet<char>();
                for (int j = i; j < s.Length; j++)
                {
                    // If the character is not in the set, add it and update maxLength
                    if (!set.Contains(s[j]))
                    {
                        set.Add(s[j]);
                        maxLength = Math.Max(maxLength, set.Count);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return maxLength;
        }
    }
}
