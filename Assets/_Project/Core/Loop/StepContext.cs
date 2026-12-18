using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Randomness;

namespace Cybertrap.Core.Loop
{
    /// <summary>What a system may use during a step: nothing else gives it the time, randomness or a way to act.</summary>
    public readonly struct StepContext
    {
        public StepContext(long step, SimRandom random, IEventPublisher events, ICommandSubmitter commands)
        {
            Step = step;
            Random = random;
            Events = events;
            Commands = commands;
        }

        /// <summary>The number of this step, counted from 1: step N is the Nth step of the game.</summary>
        public long Step { get; }

        /// <summary>The seeded generator. Systems never use System.Random or UnityEngine.Random.</summary>
        public SimRandom Random { get; }

        /// <summary>Queues an event. It is delivered at the end of this step, after every system has run.</summary>
        public IEventPublisher Events { get; }

        /// <summary>Submits a command (as the system actor). It runs at the start of the next frame, never inside this step.</summary>
        public ICommandSubmitter Commands { get; }
    }
}
