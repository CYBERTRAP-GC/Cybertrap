using System;
using System.Collections.Generic;
using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Screens
{
    /// <summary>One screen of the game, as the screen table describes it.</summary>
    public sealed class ScreenDefinition
    {
        private readonly HashSet<ActorRole> _roles;

        /// <param name="id">The name the code and the saves use.</param>
        /// <param name="sceneName">The scene that holds the screen (decision D6).</param>
        /// <param name="key">The number key that opens it.</param>
        /// <param name="roles">Who sees this screen in team mode.</param>
        /// <param name="unlockAct">The first act in which it can be opened.</param>
        /// <param name="textKey">The key of its name in the text table.</param>
        /// <param name="lockedTextKey">The key of what to say while it is locked; null for a screen open from the start.</param>
        public ScreenDefinition(
            string id, string sceneName, int key, IReadOnlyCollection<ActorRole> roles, int unlockAct, string textKey,
            string lockedTextKey)
        {
            Id = Required(id, nameof(id));
            SceneName = Required(sceneName, nameof(sceneName));
            TextKey = Required(textKey, nameof(textKey));
            if (roles == null || roles.Count == 0)
            {
                throw new ArgumentException($"screen '{id}' needs at least one role", nameof(roles));
            }

            if (unlockAct > Acts.ActNumbers.First && string.IsNullOrEmpty(lockedTextKey))
            {
                throw new ArgumentException($"screen '{id}' can be locked, it needs a locked text", nameof(lockedTextKey));
            }

            Key = key;
            UnlockAct = unlockAct;
            LockedTextKey = lockedTextKey;
            _roles = new HashSet<ActorRole>(roles);
        }

        public string Id { get; }

        public string SceneName { get; }

        public int Key { get; }

        public int UnlockAct { get; }

        public string TextKey { get; }

        public string LockedTextKey { get; }

        public bool IsFor(ActorRole role)
        {
            return _roles.Contains(role);
        }

        public bool IsLockedIn(int act)
        {
            return act < UnlockAct;
        }

        private static string Required(string value, string name)
        {
            return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"a screen needs its {name}", name) : value;
        }
    }
}
