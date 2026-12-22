using System;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Commands;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>Plugs the alert commands into the command bus.</summary>
    public static class AlertCommands
    {
        public static void Register(CommandBus bus, AlertDesk desk, HostSuspicion suspicion)
        {
            if (desk == null)
            {
                throw new ArgumentNullException(nameof(desk));
            }

            if (suspicion == null)
            {
                throw new ArgumentNullException(nameof(suspicion));
            }

            bus.AddRule(new AlertCommandRule(desk));
            bus.Register(QualifyAlertCommand.Id, QualifyAlertCommand.From, command =>
            {
                if (desk.Qualify(command.AlertNumber, command.Verdict))
                {
                    suspicion.Review(desk.At(command.AlertNumber - 1).HostIndex);
                }
            });
        }
    }
}
