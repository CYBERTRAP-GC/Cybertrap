using System;
using System.Collections.Generic;
using Cybertrap.Core.Acts;

namespace Cybertrap.Core.Screens
{
    /// <summary>Every screen of the game, in the order of their number keys.</summary>
    public sealed class ScreenTable
    {
        public ScreenTable(IReadOnlyList<ScreenDefinition> screens)
        {
            if (screens == null || screens.Count == 0)
            {
                throw new ArgumentException("the table has no screen", nameof(screens));
            }

            var ordered = new List<ScreenDefinition>(screens);
            ordered.Sort((left, right) => left.Key.CompareTo(right.Key));
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < ordered.Count; i++)
            {
                Check(ordered[i], ids);
                if (i > 0 && ordered[i].Key == ordered[i - 1].Key)
                {
                    throw new ArgumentException($"two screens use the key {ordered[i].Key}", nameof(screens));
                }
            }

            Screens = ordered;
        }

        public IReadOnlyList<ScreenDefinition> Screens { get; }

        private static void Check(ScreenDefinition screen, HashSet<string> ids)
        {
            if (!ids.Add(screen.Id))
            {
                throw new ArgumentException($"the screen '{screen.Id}' is listed twice", nameof(screen));
            }

            if (screen.Key < ScreenKeys.First || screen.Key > ScreenKeys.Last)
            {
                throw new ArgumentException(
                    $"screen '{screen.Id}': the key must be from {ScreenKeys.First} to {ScreenKeys.Last}", nameof(screen));
            }

            if (screen.UnlockAct < ActNumbers.First || screen.UnlockAct > ActNumbers.Last)
            {
                throw new ArgumentException(
                    $"screen '{screen.Id}': the unlock act must be from {ActNumbers.First} to {ActNumbers.Last}",
                    nameof(screen));
            }
        }
    }
}
