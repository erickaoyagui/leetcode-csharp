using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class BestTimeToBuySellStockSolution
    {
        public int MaxProfit(int[] prices)
        {
            int maxProfit = 0;
            int minBuy = int.MaxValue;
            int difference;

            // Special case: For prices with less than 2 elements
            if (prices.Length < 2) return maxProfit;

            // Iterates searching for the Buy Day
            for (int i = 0; i < prices.Length; i++)
            {
                // Only iterates for i if the new element is lower than the minimum
                if (prices[i] < minBuy)
                {
                    // Updates the new price
                    minBuy = prices[i];
                    continue;
                }
                difference = prices[i] - minBuy;
                if (difference > maxProfit) maxProfit = difference;
            }
            return maxProfit;
        }
    }
}