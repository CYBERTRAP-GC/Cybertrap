namespace Cybertrap.Core.Commands
{
    /// <summary>Who submitted a command: a role, and the player behind it (null for the system).</summary>
    public readonly struct Actor
    {
        public Actor(ActorRole role, string playerId)
        {
            Role = role;
            PlayerId = playerId;
        }

        /// <summary>The scenario and the attacker act as the system.</summary>
        public static Actor System => new Actor(ActorRole.System, null);

        public ActorRole Role { get; }

        public string PlayerId { get; }
    }
}
