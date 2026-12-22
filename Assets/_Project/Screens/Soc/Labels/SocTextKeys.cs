using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.Soc.Labels
{
    /// <summary>The keys of the texts the SOC screen shows.</summary>
    public static class SocTextKeys
    {
        public const string FeedTitle = "soc.feed.title";
        public const string FeedEmpty = "soc.feed.empty";
        public const string FilterAll = "soc.filter.all";
        public const string FilterUnqualified = "soc.filter.unqualified";
        public const string FilterCritical = "soc.filter.critical";
        public const string LogsTitle = "soc.logs.title";
        public const string LogsPending = "soc.logs.pending";
        public const string SheetTitle = "soc.sheet.title";
        public const string SheetEmpty = "soc.sheet.empty";
        public const string SheetNoHost = "soc.sheet.no_host";
        public const string SheetSite = "soc.sheet.site";
        public const string SheetVlan = "soc.sheet.vlan";
        public const string SheetSubnet = "soc.sheet.subnet";
        public const string SheetRole = "soc.sheet.role";
        public const string SheetState = "soc.sheet.state";

        public static string Severity(AlertSeverity severity)
        {
            switch (severity)
            {
                case AlertSeverity.Info: return "soc.severity.info";
                case AlertSeverity.Low: return "soc.severity.low";
                case AlertSeverity.Medium: return "soc.severity.medium";
                case AlertSeverity.High: return "soc.severity.high";
                default: return "soc.severity.critical";
            }
        }

        /// <param name="verdict">True or false positive: an unqualified alert shows no verdict.</param>
        public static string Verdict(AlertVerdict verdict)
        {
            return verdict == AlertVerdict.TruePositive ? "soc.verdict.true_positive" : "soc.verdict.false_positive";
        }

        public static string State(HostState state)
        {
            switch (state)
            {
                case HostState.Healthy: return "host.state.healthy";
                case HostState.Suspect: return "host.state.suspect";
                case HostState.Infected: return "host.state.infected";
                case HostState.Encrypted: return "host.state.encrypted";
                default: return "host.state.isolated";
            }
        }

        public static string Role(HostRole role)
        {
            switch (role)
            {
                case HostRole.Workstation: return "host.role.workstation";
                case HostRole.Server: return "host.role.server";
                case HostRole.DomainController: return "host.role.domain_controller";
                case HostRole.Backup: return "host.role.backup";
                default: return "host.role.ai_agent";
            }
        }

        /// <summary>Every key the screen can ask for, so a test finds a missing text.</summary>
        public static IEnumerable<string> All()
        {
            yield return FeedTitle;
            yield return FeedEmpty;
            yield return FilterAll;
            yield return FilterUnqualified;
            yield return FilterCritical;
            yield return Verdict(AlertVerdict.TruePositive);
            yield return Verdict(AlertVerdict.FalsePositive);
            yield return LogsTitle;
            yield return LogsPending;
            yield return SheetTitle;
            yield return SheetEmpty;
            yield return SheetNoHost;
            yield return SheetSite;
            yield return SheetVlan;
            yield return SheetSubnet;
            yield return SheetRole;
            yield return SheetState;
            foreach (AlertSeverity severity in (AlertSeverity[])Enum.GetValues(typeof(AlertSeverity)))
            {
                yield return Severity(severity);
            }

            foreach (HostState state in (HostState[])Enum.GetValues(typeof(HostState)))
            {
                yield return State(state);
            }

            foreach (HostRole role in (HostRole[])Enum.GetValues(typeof(HostRole)))
            {
                yield return Role(role);
            }
        }
    }
}
