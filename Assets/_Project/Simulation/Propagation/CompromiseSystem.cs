using System;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>
    /// What happens to a host once it is infected, however it was: it is encrypted after a while, and
    /// its EDR may report it. Isolating it stops the pending encryption; released, it starts again.
    /// </summary>
    public sealed class CompromiseSystem : ISimulationSystem
    {
        private const long NotYet = 0;
        private const long Never = -1;

        private readonly ItModel _model;
        private readonly PropagationSettings _settings;
        private readonly int _stepsPerGameSecond;
        private readonly IHostStates _hosts;
        private readonly HostAutomaton _automaton;
        private readonly long[] _heldSince;
        private readonly long[] _encryptAt;
        private readonly long[] _detectAt;

        public CompromiseSystem(
            ItModel model, PropagationSettings settings, int stepsPerGameSecond, IHostStates hosts,
            HostAutomaton automaton)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _hosts = hosts ?? throw new ArgumentNullException(nameof(hosts));
            _automaton = automaton ?? throw new ArgumentNullException(nameof(automaton));
            _stepsPerGameSecond = stepsPerGameSecond;
            _heldSince = new long[model.Hosts.Count];
            _encryptAt = new long[model.Hosts.Count];
            _detectAt = new long[model.Hosts.Count];
        }

        /// <summary>The step the attacker got the host, or 0 when it does not hold it.</summary>
        public long HeldSince(int hostIndex)
        {
            return _heldSince[hostIndex];
        }

        public void Step(in StepContext context)
        {
            for (int i = 0; i < _heldSince.Length; i++)
            {
                switch (_hosts.StateOf(i))
                {
                    case HostState.Infected:
                        Follow(i, context);
                        Encrypt(i, context);
                        break;
                    case HostState.Encrypted:
                        Follow(i, context);
                        break;
                    case HostState.Isolated:
                        _encryptAt[i] = NotYet;
                        Report(i, context);
                        break;
                    default:
                        _heldSince[i] = _encryptAt[i] = _detectAt[i] = NotYet;
                        break;
                }
            }
        }

        public CompromiseState Capture()
        {
            return new CompromiseState
            {
                HeldSince = (long[])_heldSince.Clone(),
                EncryptAt = (long[])_encryptAt.Clone(),
                DetectAt = (long[])_detectAt.Clone(),
            };
        }

        public void Restore(CompromiseState state)
        {
            if (state?.HeldSince?.Length != _heldSince.Length || state.EncryptAt?.Length != _heldSince.Length
                || state.DetectAt?.Length != _heldSince.Length)
            {
                throw new ArgumentException($"the saved timers are not for {_heldSince.Length} hosts", nameof(state));
            }

            state.HeldSince.CopyTo(_heldSince, 0);
            state.EncryptAt.CopyTo(_encryptAt, 0);
            state.DetectAt.CopyTo(_detectAt, 0);
        }

        private void Follow(int host, in StepContext context)
        {
            if (_heldSince[host] == NotYet)
            {
                _heldSince[host] = context.Step;
                _detectAt[host] = DrawDetection(host, context);
            }

            Report(host, context);
        }

        private void Encrypt(int host, in StepContext context)
        {
            if (_encryptAt[host] == NotYet)
            {
                _encryptAt[host] = context.Step + DrawSteps(_settings.EncryptionDelay, context.Random);
            }

            if (context.Step >= _encryptAt[host])
            {
                _automaton.TryApply(host, HostTrigger.Encrypt);
            }
        }

        private long DrawDetection(int host, in StepContext context)
        {
            double chance = _settings.EdrAlertChancePercent / PropagationConstants.PercentPerUnit;
            return _model.Hosts[host].HasEdr && context.Random.Chance(chance)
                ? context.Step + DrawSteps(_settings.EdrAlertDelay, context.Random)
                : Never;
        }

        private void Report(int host, in StepContext context)
        {
            if (_detectAt[host] > NotYet && context.Step >= _detectAt[host])
            {
                context.Events.Publish(new InfectionDetected(host));
                _detectAt[host] = Never;
            }
        }

        private long DrawSteps(DelayRange range, SimRandom random)
        {
            return (long)random.NextInt(range.Min, range.Max + 1) * _stepsPerGameSecond;
        }
    }
}
