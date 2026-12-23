using System;
using System.Globalization;

namespace Cybertrap.Core.Market
{
    /// <summary>
    /// The numbers of a quote as they are displayed. The sign and the unit belong to the text table,
    /// so this only writes figures, with the decimal separator of the language.
    /// </summary>
    public static class StockQuoteNumbers
    {
        private const int ChangeDecimals = 1;
        private const string PriceFormat = "0.00";
        private const string ChangeFormat = "0.0";

        public static string Price(double price, string decimalSeparator)
        {
            return Write(price, PriceFormat, decimalSeparator);
        }

        /// <summary>The size of the move, without its sign.</summary>
        public static string Change(double changePercent, string decimalSeparator)
        {
            return Write(Math.Abs(Displayed(changePercent)), ChangeFormat, decimalSeparator);
        }

        /// <summary>Decided on the displayed value: a move that shows as 0.0 is flat.</summary>
        public static StockTrend Trend(double changePercent)
        {
            double displayed = Displayed(changePercent);
            if (displayed > 0)
            {
                return StockTrend.Up;
            }

            return displayed < 0 ? StockTrend.Down : StockTrend.Flat;
        }

        private static double Displayed(double changePercent)
        {
            return Math.Round(changePercent, ChangeDecimals, MidpointRounding.AwayFromZero);
        }

        private static string Write(double value, string format, string decimalSeparator)
        {
            NumberFormatInfo invariant = NumberFormatInfo.InvariantInfo;
            return value.ToString(format, invariant).Replace(invariant.NumberDecimalSeparator, decimalSeparator);
        }
    }
}
