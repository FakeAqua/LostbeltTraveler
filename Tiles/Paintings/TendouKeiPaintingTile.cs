using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace LostbeltTraveler.Tiles.Paintings
{
    public class TendouKeiPaintingTile : ModTile
    {
        public override string Texture => AssetsMatcher.Tiles(Name);
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileWaterDeath[Type] = false;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.Width = 10;
            TileObjectData.newTile.Height = 10;
            TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(2, 2);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            DustType = DustID.GemDiamond;
            AddMapEntry(new Color(99, 50, 30), Language.GetText("MapObject.Painting"));

        }
    }
}
