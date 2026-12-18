namespace Cybertrap.Core.Events
{
    /// <summary>A player or the system took a decision. The recorder keeps it for the debrief, the economy may react.</summary>
    public readonly struct DecisionTaken : IGameEvent
    {
        public DecisionTaken(string decisionId, string actorId)
        {
            DecisionId = decisionId;
            ActorId = actorId;
        }

        /// <summary>Id of the decision (a command type or a dialogue choice), stable across languages.</summary>
        public string DecisionId { get; }

        /// <summary>Who took it: a role id, or the system.</summary>
        public string ActorId { get; }
    }
}
