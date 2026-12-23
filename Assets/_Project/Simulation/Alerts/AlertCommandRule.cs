using Cybertrap.Core.Alerts;
using Cybertrap.Core.Commands;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// Refuses a verdict on an alert that was never raised. No role is checked yet: the rights of each
    /// role come with T132.
    /// </summary>
    internal sealed class AlertCommandRule : ICommandRule
    {
        private readonly IAlertFeed _feed;

        public AlertCommandRule(IAlertFeed feed)
        {
            _feed = feed;
        }

        public CommandRejection Check(Actor actor, ICommand command)
        {
            if (command is QualifyAlertCommand qualify && (qualify.AlertNumber < 1 || qualify.AlertNumber > _feed.Count))
            {
                return CommandRejection.InvalidArgument;
            }

            return CommandRejection.None;
        }
    }
}
