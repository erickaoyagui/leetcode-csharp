using Solutions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    public class BestTimeToBuySellStockTests
    {
        readonly BestTimeToBuySellStockSolution solution = new BestTimeToBuySellStockSolution();
        [Fact]
        public void Test1()
        {
            // Arrange
            int[] prices = [7, 1, 5, 3, 6, 4];
            int expected = 5;

            // Act
            int result = solution.MaxProfit(prices);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            // Arrange
            int[] prices = [7, 6, 4, 3, 1];
            int expected = 0;

            // Act
            int result = solution.MaxProfit(prices);

            // Assert
            Xunit.Assert.Equal(expected, result);
        }
    }
}