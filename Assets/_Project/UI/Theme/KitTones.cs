using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// Base tones of the 3D kit (floors, walls, desks, equipment, people). They are lighter than the
    /// interface palette, which is made for a dark screen. First values read on mockup board 15,
    /// to be confirmed by the art charter (T042).
    /// </summary>
    [Serializable]
    public sealed class KitTones
    {
        [SerializeField] private Color _floor;
        [SerializeField] private Color _floorAlt;
        [SerializeField] private Color _wall;
        [SerializeField] private Color _glass;
        [SerializeField] private Color _deskTop;
        [SerializeField] private Color _equipment;
        [SerializeField] private Color _equipmentPlatform;
        [SerializeField] private Color _plant;
        [SerializeField] private Color _plantPot;
        [SerializeField] private Color _counter;
        [SerializeField] private Color _skin;
        [SerializeField] private Color _clothing;
        [SerializeField] private Color _floorSector;

        public Color Floor => _floor;

        public Color FloorAlt => _floorAlt;

        public Color Wall => _wall;

        public Color Glass => _glass;

        public Color DeskTop => _deskTop;

        /// <summary>Dark equipment: chairs, server racks, monitor bodies.</summary>
        public Color Equipment => _equipment;

        public Color EquipmentPlatform => _equipmentPlatform;

        public Color Plant => _plant;

        public Color PlantPot => _plantPot;

        public Color Counter => _counter;

        public Color Skin => _skin;

        public Color Clothing => _clothing;

        /// <summary>The floor under the desks of one zone, so that zones read apart (US17).</summary>
        public Color FloorSector => _floorSector;
    }
}
