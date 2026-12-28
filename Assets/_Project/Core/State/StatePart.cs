using System;

namespace Cybertrap.Core.State
{
    /// <summary>
    /// One owner of game state, as <see cref="GameState"/> sees it: a name written in saves, the type
    /// a serializer has to fill, and how to read the state out and put it back. That type is a plain
    /// class with settable properties, so any format can carry it.
    /// </summary>
    public sealed class StatePart
    {
        private readonly Func<object> _capture;
        private readonly Action<object> _restore;

        private StatePart(string key, Type stateType, Func<object> capture, Action<object> restore)
        {
            Key = key;
            StateType = stateType;
            _capture = capture;
            _restore = restore;
        }

        public string Key { get; }

        public Type StateType { get; }

        /// <param name="key">Stable name of the part, unique in a game.</param>
        /// <param name="capture">Gives a copy of the state: the owner going on must not change it.</param>
        /// <param name="restore">Takes a state back; throws ArgumentException when it does not fit this game.</param>
        public static StatePart Of<TState>(string key, Func<TState> capture, Action<TState> restore)
            where TState : class
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("a state part needs a name", nameof(key));
            }

            if (capture == null)
            {
                throw new ArgumentNullException(nameof(capture));
            }

            if (restore == null)
            {
                throw new ArgumentNullException(nameof(restore));
            }

            return new StatePart(key, typeof(TState), capture, state => restore(
                state as TState ?? throw new ArgumentException($"'{key}' was given a state of the wrong type")));
        }

        public object Capture()
        {
            return _capture();
        }

        public void Restore(object state)
        {
            _restore(state);
        }
    }
}
