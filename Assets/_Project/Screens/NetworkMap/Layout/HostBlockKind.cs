namespace Cybertrap.Screens.NetworkMap.Layout
{
    public enum HostBlockKind
    {
        /// <summary>The workstations of one desk in one VLAN, drawn as a single block (decision D9).</summary>
        WorkstationGroup,

        /// <summary>A host with a part of its own (server, domain controller, AI agent), drawn alone.</summary>
        SingleHost,
    }
}
