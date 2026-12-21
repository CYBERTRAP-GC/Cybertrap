using System;
using System.Collections.Generic;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// How the host blocks of one VLAN sit: the workstation group cards first, in rows, then the
    /// smaller server tiles in rows under them. An empty VLAN keeps the room of one card.
    /// </summary>
    internal readonly struct BlockArrangement
    {
        private readonly NetworkMapLayoutSettings _settings;
        private readonly List<HostBlock> _cards;
        private readonly List<HostBlock> _tiles;
        private readonly GridMetrics _cardGrid;
        private readonly GridMetrics _tileGrid;

        public BlockArrangement(IReadOnlyList<HostBlock> blocks, NetworkMapLayoutSettings settings)
        {
            _settings = settings;
            _cards = new List<HostBlock>();
            _tiles = new List<HostBlock>();
            foreach (HostBlock block in blocks)
            {
                (block.Kind == HostBlockKind.WorkstationGroup ? _cards : _tiles).Add(block);
            }

            bool keepOneCard = _tiles.Count == 0;
            _cardGrid = GridMetrics.For(
                keepOneCard ? Math.Max(_cards.Count, 1) : _cards.Count, settings.HostBlockColumns,
                settings.HostBlockWidth, settings.HostBlockHeight, settings.Gap);
            _tileGrid = GridMetrics.For(
                _tiles.Count, settings.ServerTileColumns, settings.ServerTileWidth, settings.ServerTileHeight,
                settings.Gap);
        }

        private bool HasCards => _cards.Count > 0 || _tiles.Count == 0;
        private bool HasTiles => _tiles.Count > 0;

        public float Width => Math.Max(HasCards ? _cardGrid.Width : 0f, HasTiles ? _tileGrid.Width : 0f);

        public float Height
        {
            get
            {
                float cards = HasCards ? _cardGrid.Height : 0f;
                float tiles = HasTiles ? _tileGrid.Height : 0f;
                return cards + tiles + (HasCards && HasTiles ? _settings.Gap : 0f);
            }
        }

        /// <summary>The blocks with their bounds, from the top left corner of the arrangement.</summary>
        public IEnumerable<HostBlock> Place(float left, float top)
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                yield return _cards[i].WithBounds(_cardGrid.Cell(i).Offset(left, top));
            }

            float tilesTop = top + (HasCards ? _cardGrid.Height + _settings.Gap : 0f);
            for (int i = 0; i < _tiles.Count; i++)
            {
                yield return _tiles[i].WithBounds(_tileGrid.Cell(i).Offset(left, tilesTop));
            }
        }
    }
}
