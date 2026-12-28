using Cybertrap.Core.Acts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Market;
using Cybertrap.Core.Text;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// What the shared interface around the screens reads, and where its actions go. The game session
    /// interface will give the same things once it exists.
    /// </summary>
    public sealed class ShellContext
    {
        public TextTable Texts { get; set; }

        /// <summary>Only read here: pausing goes through <see cref="Commands"/>.</summary>
        public GameClock Clock { get; set; }

        public IStockTicker Stock { get; set; }

        public IActProgress Acts { get; set; }

        public CommandBus Commands { get; set; }

        /// <summary>Who plays in front of this screen.</summary>
        public Actor Actor { get; set; }
    }
}
