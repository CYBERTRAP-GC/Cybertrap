using System;
using System.Collections.Generic;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>Which links of the network the players cut. Nothing crosses a cut link.</summary>
    public sealed class LinkStates
    {
        private readonly bool[] _cut;

        public LinkStates(int linkCount)
        {
            _cut = new bool[linkCount];
        }

        public bool IsCut(int linkIndex)
        {
            return _cut[linkIndex];
        }

        /// <summary>Whether traffic that can take any of these links still has one.</summary>
        public bool AnyOpen(IReadOnlyList<int> links)
        {
            for (int i = 0; i < links.Count; i++)
            {
                if (!_cut[links[i]])
                {
                    return true;
                }
            }

            return false;
        }

        public void SetCut(int linkIndex, bool isCut)
        {
            _cut[linkIndex] = isCut;
        }

        public LinkStatesState Capture()
        {
            return new LinkStatesState { Cut = (bool[])_cut.Clone() };
        }

        public void Restore(LinkStatesState state)
        {
            if (state?.Cut?.Length != _cut.Length)
            {
                throw new ArgumentException($"the saved links are not the {_cut.Length} of this model", nameof(state));
            }

            state.Cut.CopyTo(_cut, 0);
        }
    }
}
