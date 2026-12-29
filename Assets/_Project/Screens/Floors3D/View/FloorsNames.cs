using Cybertrap.Core.Model;
using Cybertrap.Core.Text;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Text keys and lines built from the data, for the floors screen.</summary>
    public static class FloorsNames
    {
        /// <summary>The same words as on the host sheet of the SOC screen.</summary>
        public static string StateKey(HostState state) =>
            FloorsConstants.StateKeyPrefix + state.ToString().ToLowerInvariant();

        /// <summary>The line over a zone: its name and how many workstations or servers it holds.</summary>
        public static string Zone(TextTable texts, string deskId, int hosts, bool servers)
        {
            var key = servers
                ? hosts == 1 ? FloorsConstants.ZoneServerKey : FloorsConstants.ZoneServersKey
                : hosts == 1 ? FloorsConstants.ZoneWorkstationKey : FloorsConstants.ZoneWorkstationsKey;
            return texts.Format(key, texts.Get(FloorsConstants.ZoneKeyPrefix + deskId), hosts);
        }
    }
}
