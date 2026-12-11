using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Tiles.Paintings;
using System.Collections.ObjectModel;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Tiles.Paints
{
    public class TendouKeiPainting : LostbeltItemClassAlt
    {
        public override string Matcher => AssetsMatcher.Items.Tiles;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.FateWhite);
        }
        public override void ExSD()
        {
            Item.DefaultToPlaceableTile(TileType<TendouKeiPaintingTile>());
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
    }
}
