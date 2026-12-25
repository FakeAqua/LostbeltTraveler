using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Handlers;
using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace LostbeltTraveler.Items.Accessories
{
    public class ConceptualBlackKey : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Equips;
        public float Damage = .1f;
        public int Crit = 10;
        public float CritDamage = .1f;
        public static int BuffTime = 5;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
        }
        public override void ExSD()
        {
            Item.width = Item.height = 32;
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.accessory = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%", CritDamage.ToPercent());
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            //黑键系列的常驻伤害加成，这样写用于防止上下位叠加
            player.Lostbelt().blackKeyExecutorDamageAdd = Damage;
            player.Lostbelt().blackKeyExecutorCriticalChanceAdd = Crit;
            player.Lostbelt().critDamageExecutor += CritDamage;
            player.Lostbelt().arcBowLevel = 3;
            player.Lostbelt().rocketCharmLevel = 2;
            //标记为黑键
            player.longInvince = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.CrossNecklace).
                AddIngredient<MiniatureBayonet>().
                AddIngredient<MachineGunTalisman>().
                AddIngredient<RocketCharm>().
                AddIngredient<LivingBar>(10).
                AddIngredient<CubistBar>(10).
                AddIngredient<EternalBar>(10).
                AddTile(TileID.TinkerersWorkbench).
                Register();
        }
    }
}
