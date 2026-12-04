using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class ContainsDuplicateSolution
    {
        public bool ContainsDuplicate(int[] nums)
        {
            // Create a HashSet to store unique numbers
            HashSet<int> hashSet = new HashSet<int>();

            // Iterate through the array
            foreach (int num in nums)
            {
                // If the number is already in the HashSet, it means we have a duplicate
                if (hashSet.Contains(num))
                {
                    return true;
                }
                hashSet.Add(num);
            }
            return false;
        }
    }
}

