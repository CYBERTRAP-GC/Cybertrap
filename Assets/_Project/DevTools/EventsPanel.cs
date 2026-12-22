using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// The panel of the event bus: publish a sample event, see it wait for the end of the step,
    /// then see it delivered. Pause the sandbox clock and the events stay pending.
    /// </summary>
    internal static class EventsPanel
    {
        // Demo values for the sample events, not game data.
        private const int SampleHostIndex = 3;
        private const int SampleAlertNumber = 1;
        private const string SampleAlertId = "sample-alert";
        private const string SampleDecisionId = "sample-decision";
        private const string SampleActorId = "devtools";

        public static void Draw(EventBus bus, EventLog log)
        {
            GUILayout.Label("Event bus");
            GUILayout.Label($"Pending: {bus.PendingCount} (delivered at the end of the next step)");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Host"))
            {
                bus.Publish(new HostStateChanged(SampleHostIndex, HostState.Infected, HostState.Encrypted));
            }

            if (GUILayout.Button("Alert"))
            {
                bus.Publish(new AlertRaised(SampleAlertNumber, SampleAlertId, SampleHostIndex));
            }

            if (GUILayout.Button("Decision"))
            {
                bus.Publish(new DecisionTaken(SampleDecisionId, SampleActorId));
            }

            if (GUILayout.Button("Clear"))
            {
                log.Clear();
            }

            GUILayout.EndHorizontal();
            foreach (string line in log.Lines)
            {
                GUILayout.Label(line);
            }
        }
    }
}
