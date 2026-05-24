using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectWeek21
{
    internal class Price
    {
        public int Cost { get; set; }
        public double ConversionRate { get; set; }

    public Price(int cost, double conversionRate)
        {
            Cost = cost;
            ConversionRate = conversionRate;
        }
    }
}
