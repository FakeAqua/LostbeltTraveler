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
    [AutoloadEquip(EquipType.Body)]
    public class HuntwitchBody : LostbeltArmor
    {
        public float Damage = .1f;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Gunwitch);
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.defense = Item.FastSetArmorDefense(46, 1);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent());
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<GunwitchBody>().
                AddIngredient<DisasterEssence>(10).
                AddIngredient(ItemID.DefenderMedal, 50).
                AddTile(TileID.WorkBenches).
                DisableDecraft().
                Register();
        }
    }
}
