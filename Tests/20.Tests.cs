using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class ValidParenthesesTests
    {
        readonly ValidParenthesesSolution solution = new ValidParenthesesSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            string s = "()";
            bool expected = true;

            // Act
            bool result = solution.IsValid(s);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            string s = "()[]{}";
            bool expected = true;

            // Act
            bool result = solution.IsValid(s);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test3()
        {
            // Arrange
            string s = "(]";
            bool expected = false;

            // Act
            bool result = solution.IsValid(s);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}