using Cybertrap.Core.Market;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Market
{
    public sealed class StockQuoteNumbersTests
    {
        private const string Comma = ",";

        [TestCase(96.1, "96,10")]
        [TestCase(84.195, "84,20")]
        [TestCase(0, "0,00")]
        public void Price_Value_HasTwoDecimalsAndTheGivenSeparator(double price, string expected)
        {
            Assert.That(StockQuoteNumbers.Price(price, Comma), Is.EqualTo(expected));
        }

        [TestCase(0.4, "0,4")]
        [TestCase(-12.4, "12,4")]
        [TestCase(-0.04, "0,0")]
        public void Change_Value_HasOneDecimalAndNoSign(double changePercent, string expected)
        {
            Assert.That(StockQuoteNumbers.Change(changePercent, Comma), Is.EqualTo(expected));
        }

        [TestCase(0.4, StockTrend.Up)]
        [TestCase(0.05, StockTrend.Up)]
        [TestCase(-12.4, StockTrend.Down)]
        [TestCase(0, StockTrend.Flat)]
        [TestCase(0.04, StockTrend.Flat)]
        [TestCase(-0.04, StockTrend.Flat)]
        public void Trend_Value_FollowsTheDisplayedNumber(double changePercent, StockTrend expected)
        {
            Assert.That(StockQuoteNumbers.Trend(changePercent), Is.EqualTo(expected));
        }
    }
}
