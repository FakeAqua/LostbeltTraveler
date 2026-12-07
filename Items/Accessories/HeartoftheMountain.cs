using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Accessories
{
    public class HeartoftheMountain : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Equips;
        public float Damage = .1f;
        public int Crit = 10;
        public static int HealAmt = 50;
        public static int Cooldown = 2;
        public static int ReduceMana = 1;
        public static int BuffTime = 8;
        public static int Defense = 1;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(),
            Crit + "%", Cooldown, HealAmt, ReduceMana, BuffTime, Defense);
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Nebula);
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Purple);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.defense = 5;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.Lostbelt().heartoftheCrystal = true;
            player.Lostbelt().heartoftheMountain = true;
            player.buffImmune[BuffType<HeartoftheCrystalBuff>()] = true;
            player.GetDamage<MagicDamageClass>() += Damage;
            player.GetCritChance<MagicDamageClass>() += Crit;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<HeartoftheCrystal>().
                AddIngredient<CrownofSilveryLight>(10).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
