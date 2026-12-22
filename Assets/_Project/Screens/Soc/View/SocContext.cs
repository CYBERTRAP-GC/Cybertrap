using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>
    /// What the SOC screen reads. All of it is read only: the screen never changes the game. The game
    /// session interface will give the same things once it exists.
    /// </summary>
    public sealed class SocContext
    {
        public IAlertFeed Alerts { get; set; }

        public AlertCatalog Catalog { get; set; }

        public ItModel Model { get; set; }

        public IHostStates Hosts { get; set; }

        public IEventStream Events { get; set; }

        public TextTable Texts { get; set; }

        /// <summary>From the clock settings, to write the time of an alert.</summary>
        public int StepsPerGameSecond { get; set; }
    }
}
