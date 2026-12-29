using Cybertrap.Core.Model;
using Cybertrap.Core.Text;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>What the floors screen reads. All of it is read only: the screen never changes the game.</summary>
    public sealed class FloorsContext
    {
        public ItModel Model { get; set; }

        public TextTable Texts { get; set; }
    }
}
