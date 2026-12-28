using System;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;

namespace Cybertrap.UI.Kit
{
    /// <summary>The class names of Kit.uss. A screen can put them on its own elements.</summary>
    public static class KitClass
    {
        public const string Root = "kit";
        public const string Fill = "kit--fill";
        public const string Panel = "kit-panel";
        public const string PanelHeader = "kit-panel__header";
        public const string PanelBody = "kit-panel__body";
        public const string Card = "kit-card";
        public const string Divided = "kit-divided";
        public const string Row = "kit-row";
        public const string Selected = "kit--selected";
        public const string Value = "kit-value";
        public const string Muted = "kit-muted";
        public const string Accent = "kit-accent";
        public const string Icon = "kit-icon";
        public const string Button = "kit-button";
        public const string Primary = "kit-button--primary";
        public const string Secondary = "kit-button--secondary";
        public const string Danger = "kit-button--danger";
        public const string Discreet = "kit-button--discreet";
        public const string Ring = "kit-ring";
        public const string Wash = "kit-wash";
        public const string Field = "kit-field";
        public const string Slider = "kit-slider";
        public const string Switch = "kit-switch";
        public const string SwitchTrack = "kit-switch__track";
        public const string SwitchKnob = "kit-switch__knob";
        public const string Segmented = "kit-segmented";
        public const string Chips = "kit-chips";
        public const string Badge = "kit-badge";
        public const string FixedTint = "kit-tint";
        public const string Notch = "kit-mood__notch";
        public const string NotchHigh = "kit-mood__notch--high";
        public const string Track = "kit-track";
        public const string Bar = "kit-bar";
        public const string Veil = "kit-veil";
        public const string Window = "kit-window";

        public static readonly HostState[] States = (HostState[])Enum.GetValues(typeof(HostState));

        public static string IconOf(string id) => "kit-icon--" + id.Replace('.', '-').Replace('_', '-');

        public static string Picto(HostState state) => "kit-picto--" + Lower(state);

        public static string Segment(HostState state) => "kit-split__part--" + Lower(state);

        public static string Severity(AlertSeverity severity) => "kit-tint--" + Lower(severity);

        private static string Lower(object value) => value.ToString().ToLowerInvariant();
    }
}
