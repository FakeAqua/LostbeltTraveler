using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Armor.Gunwitch;
using LostbeltTraveler.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.Huntwitch
{
    [AutoloadEquip(EquipType.Legs)]
    public class HuntwitchLegs : LostbeltArmor
    {
        public int Crit = 30;
        public float MoveSpeed = .25f;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Gunwitch);
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.defense = Item.FastSetArmorDefense(46, 2);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MoveSpeed.ToPercent(), Crit + "%");
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<ExecutorDamageClass>() += Crit;
            player.moveSpeed += MoveSpeed;

        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<GunwitchLegs>().
                AddIngredient<DisasterEssence>(10).
                AddIngredient(ItemID.DefenderMedal, 50).
                AddTile(TileID.WorkBenches).
                DisableDecraft().
                Register();
        }
    }
}
