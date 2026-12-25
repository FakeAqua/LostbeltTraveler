using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.SaintChurch
{
    [AutoloadEquip(EquipType.Legs)]
    public class SaintChurchLegs : LostbeltArmor
    {
        public float MoveSpeed = .3f;
        public float RunSpeedAcceleration = 1.25f;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateGolden);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MoveSpeed.ToPercent(), RunSpeedAcceleration + "x");
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(50, 2);
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += MoveSpeed;
            player.runAcceleration *= RunSpeedAcceleration;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 15).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
