using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// Where each theme color sits in the 64 x 16 palette texture of the 3D kit (T_Palette).
    /// The texture is a grid of 4 x 4 pixel cells, 16 columns by 4 rows. Row 0 holds the day palette,
    /// row 1 the crisis palette, in the same columns, followed by the five host state colors.
    /// Row 2 holds the base tones of the 3D kit.
    /// The texture is generated from the theme, never painted by hand.
    /// </summary>
    public static class PaletteLayout
    {
        public const int TextureWidth = 64;
        public const int TextureHeight = 16;
        public const int CellSize = 4;
        public const int Columns = TextureWidth / CellSize;
        public const int Rows = TextureHeight / CellSize;

        public const int DayRow = 0;
        public const int CrisisRow = 1;
        public const int KitRow = 2;

        public const int NightColumn = 0;
        public const int SlateColumn = 1;
        public const int SurfaceColumn = 2;
        public const int RuleColumn = 3;
        public const int TextColumn = 4;
        public const int AccentTextColumn = 5;
        public const int AccentFillColumn = 6;
        public const int HealthyColumn = 7;
        public const int SuspectColumn = 8;
        public const int InfectedColumn = 9;
        public const int EncryptedColumn = 10;
        public const int IsolatedColumn = 11;

        // Row 2: base tones of the 3D kit.
        public const int KitFloorColumn = 0;
        public const int KitFloorAltColumn = 1;
        public const int KitWallColumn = 2;
        public const int KitGlassColumn = 3;
        public const int KitDeskTopColumn = 4;
        public const int KitEquipmentColumn = 5;
        public const int KitEquipmentPlatformColumn = 6;
        public const int KitPlantColumn = 7;
        public const int KitPlantPotColumn = 8;
        public const int KitCounterColumn = 9;
        public const int KitSkinColumn = 10;
        public const int KitClothingColumn = 11;
        public const int KitFloorSectorColumn = 12;

        /// <summary>Cells nobody uses yet are painted with this color, so a wrong UV shows at once.</summary>
        public static readonly Color UnusedColor = Color.magenta;

        public readonly struct Cell
        {
            public Cell(int column, int row, Color color)
            {
                Column = column;
                Row = row;
                Color = color;
            }

            public int Column { get; }

            public int Row { get; }

            public Color Color { get; }
        }

        /// <summary>The UV at the middle of a cell, row 0 being the top row of the picture.</summary>
        public static Vector2 CellCenterUv(int column, int row)
        {
            var x = (column * CellSize + CellSize * 0.5f) / TextureWidth;
            var y = 1f - (row * CellSize + CellSize * 0.5f) / TextureHeight;
            return new Vector2(x, y);
        }

        /// <summary>Every used cell with its color. The single mapping read by the builder and the tests.</summary>
        public static IEnumerable<Cell> UsedCells(UITheme theme)
        {
            foreach (var cell in PaletteCells(theme.Day, DayRow, theme.HostStates))
            {
                yield return cell;
            }

            foreach (var cell in PaletteCells(theme.Crisis, CrisisRow, theme.HostStates))
            {
                yield return cell;
            }

            foreach (var cell in KitCells(theme.Kit))
            {
                yield return cell;
            }
        }

        private static IEnumerable<Cell> KitCells(KitTones kit)
        {
            yield return new Cell(KitFloorColumn, KitRow, kit.Floor);
            yield return new Cell(KitFloorAltColumn, KitRow, kit.FloorAlt);
            yield return new Cell(KitWallColumn, KitRow, kit.Wall);
            yield return new Cell(KitGlassColumn, KitRow, kit.Glass);
            yield return new Cell(KitDeskTopColumn, KitRow, kit.DeskTop);
            yield return new Cell(KitEquipmentColumn, KitRow, kit.Equipment);
            yield return new Cell(KitEquipmentPlatformColumn, KitRow, kit.EquipmentPlatform);
            yield return new Cell(KitPlantColumn, KitRow, kit.Plant);
            yield return new Cell(KitPlantPotColumn, KitRow, kit.PlantPot);
            yield return new Cell(KitCounterColumn, KitRow, kit.Counter);
            yield return new Cell(KitSkinColumn, KitRow, kit.Skin);
            yield return new Cell(KitClothingColumn, KitRow, kit.Clothing);
            yield return new Cell(KitFloorSectorColumn, KitRow, kit.FloorSector);
        }

        private static IEnumerable<Cell> PaletteCells(PaletteSet set, int row, HostStateColors states)
        {
            yield return new Cell(NightColumn, row, set.Night);
            yield return new Cell(SlateColumn, row, set.Slate);
            yield return new Cell(SurfaceColumn, row, set.Surface);
            yield return new Cell(RuleColumn, row, set.Rule);
            yield return new Cell(TextColumn, row, set.Text);
            yield return new Cell(AccentTextColumn, row, set.AccentText);
            yield return new Cell(AccentFillColumn, row, set.AccentFill);
            yield return new Cell(HealthyColumn, row, states.Healthy);
            yield return new Cell(SuspectColumn, row, states.Suspect);
            yield return new Cell(InfectedColumn, row, states.Infected);
            yield return new Cell(EncryptedColumn, row, states.Encrypted);
            yield return new Cell(IsolatedColumn, row, states.Isolated);
        }
    }
}
