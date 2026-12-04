using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class ContainsDuplicateTests
    {
        readonly ContainsDuplicateSolution solution = new ContainsDuplicateSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            int[] nums = { 1, 2, 3, 1 };
            bool expected = true;

            // Act
            bool result = solution.ContainsDuplicate(nums);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            int[] nums = { 1, 2, 3, 4 };
            bool expected = false;

            // Act
            bool result = solution.ContainsDuplicate(nums);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}               