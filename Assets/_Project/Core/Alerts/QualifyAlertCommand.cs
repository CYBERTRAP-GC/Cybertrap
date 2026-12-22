using System;
using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Alerts
{
    /// <summary>Calls an alert a true or a false positive. A later verdict on the same alert replaces it.</summary>
    public sealed class QualifyAlertCommand : ICommand
    {
        public const string Id = "alert.qualify";
        public const string AlertNumberKey = "alertNumber";
        public const string VerdictKey = "verdict";

        private const string TrueText = "truePositive";
        private const string FalseText = "falsePositive";

        public QualifyAlertCommand(int alertNumber, AlertVerdict verdict)
        {
            if (verdict != AlertVerdict.TruePositive && verdict != AlertVerdict.FalsePositive)
            {
                throw new ArgumentOutOfRangeException(nameof(verdict), verdict, "a verdict is true or false positive");
            }

            AlertNumber = alertNumber;
            Verdict = verdict;
        }

        /// <summary>The number of the alert in the feed, not its id in the catalog.</summary>
        public int AlertNumber { get; }

        public AlertVerdict Verdict { get; }

        public string TypeId => Id;

        public int DurationGameSeconds => 0;

        public static QualifyAlertCommand From(CommandArguments arguments)
        {
            string text = arguments.GetString(VerdictKey);
            if (text != TrueText && text != FalseText)
            {
                throw new ArgumentException($"unknown verdict '{text}'", nameof(arguments));
            }

            return new QualifyAlertCommand(
                arguments.GetInt(AlertNumberKey),
                text == TrueText ? AlertVerdict.TruePositive : AlertVerdict.FalsePositive);
        }

        public void WriteArguments(CommandArguments arguments)
        {
            arguments.Add(AlertNumberKey, AlertNumber);
            arguments.Add(VerdictKey, Verdict == AlertVerdict.TruePositive ? TrueText : FalseText);
        }
    }
}
