using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class LongestSubstringWithoutRepeatingCharsTests
    {
        readonly LongestSubstringWithoutRepeatingCharsSolution solution = new LongestSubstringWithoutRepeatingCharsSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            string s = "abcabcbb";
            int expected = 3;

            // Act
            int result = solution.LengthOfLongestSubstring(s);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            string s = "bbbbb";
            int expected = 1;

            // Act
            int result = solution.LengthOfLongestSubstring(s);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}               