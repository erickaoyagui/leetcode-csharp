using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class PalindromeNumberTests
    {
        readonly PalindromeNumberSolution solution = new PalindromeNumberSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            int x = 121;
            bool expected = true;

            // Act
            bool result = solution.IsPalindrome(x);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            int x = -121;
            bool expected = false;

            // Act
            bool result = solution.IsPalindrome(x);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}               