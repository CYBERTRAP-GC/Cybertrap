using Cybertrap.Core.Model;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    /// <summary>Host states set by hand, changed without any event, as a loaded save does.</summary>
    internal sealed class TestHostStates : IHostStates
    {
        private readonly HostState[] _states;

        public TestHostStates(int count)
        {
            _states = new HostState[count];
        }

        public int Count => _states.Length;

        public HostState StateOf(int hostIndex) => _states[hostIndex];

        public HostState StateBeforeIsolation(int hostIndex) => HostState.Healthy;

        public void Set(int hostIndex, HostState state) => _states[hostIndex] = state;
    }
}
