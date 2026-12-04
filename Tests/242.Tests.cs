using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class ValidAnagramTests
    {
        readonly ValidAnagramSolution solution = new ValidAnagramSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            string s = "anagram";
            string t = "nagaram";
            bool expected = true;

            // Act
            bool result = solution.IsAnagram(s, t);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            string s = "rat";
            string t = "car";
            bool expected = false;

            // Act
            bool result = solution.IsAnagram(s, t);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}               