using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectWeek21
{
    internal class Currency
    {
        public static double EUR { get; } = 0.86;
        public static double SEK { get; } = 9.39;
        public static double USD { get; } = 1;

        public static string EuroSymbol { get;  } = "€";
        public static string DollarSymbol { get; } = "$";
        public static string KronorSymbol { get; } = "kr";
    }
}
