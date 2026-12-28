using System;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Loop;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// A stand-in for the scenario sequencer (T047): plays the cues of the script at their game time,
    /// in the scenario phase of the step. A host that refuses the action stays as it is.
    /// </summary>
    public sealed class ScriptedScenarioSystem : ISimulationSystem
    {
        private readonly AlertScript _script;
        private readonly int _stepsPerGameSecond;
        private readonly AlertDesk _desk;
        private readonly HostAutomaton _automaton;
        private int _next;

        public ScriptedScenarioSystem(AlertScript script, int stepsPerGameSecond, AlertDesk desk, HostAutomaton automaton)
        {
            _script = script ?? throw new ArgumentNullException(nameof(script));
            _desk = desk ?? throw new ArgumentNullException(nameof(desk));
            _automaton = automaton ?? throw new ArgumentNullException(nameof(automaton));
            if (stepsPerGameSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stepsPerGameSecond), stepsPerGameSecond, "must be positive");
            }

            _stepsPerGameSecond = stepsPerGameSecond;
        }

        public ScriptedScenarioState Capture()
        {
            return new ScriptedScenarioState { NextCue = _next };
        }

        public void Restore(ScriptedScenarioState state)
        {
            if (state == null || state.NextCue < 0 || state.NextCue > _script.Cues.Count)
            {
                throw new ArgumentException("the saved place in the script is outside it", nameof(state));
            }

            _next = state.NextCue;
        }

        public void Step(in StepContext context)
        {
            while (_next < _script.Cues.Count
                && _script.Cues[_next].AtGameSeconds * _stepsPerGameSecond <= context.Step)
            {
                Play(_script.Cues[_next++], context.Step);
            }
        }

        private void Play(ScriptedCue cue, long step)
        {
            if (cue.HostAction != ScriptedHostAction.None)
            {
                _automaton.TryApply(cue.HostIndex, TriggerOf(cue.HostAction));
            }

            if (cue.AlertId != null)
            {
                _desk.Raise(cue.AlertId, cue.HostIndex, step);
            }
        }

        private static HostTrigger TriggerOf(ScriptedHostAction action)
        {
            switch (action)
            {
                case ScriptedHostAction.Infect: return HostTrigger.Infect;
                case ScriptedHostAction.Encrypt: return HostTrigger.Encrypt;
                default: throw new ArgumentOutOfRangeException(nameof(action), action, "no trigger");
            }
        }
    }
}
