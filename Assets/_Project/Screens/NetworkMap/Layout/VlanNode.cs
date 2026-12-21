namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>The box of one VLAN, inside the box of its site.</summary>
    public sealed class VlanNode
    {
        public VlanNode(int vlanIndex, MapRect bounds)
        {
            VlanIndex = vlanIndex;
            Bounds = bounds;
        }

        public int VlanIndex { get; }
        public MapRect Bounds { get; }
    }
}
