using ContinentOfJourney.Buffs;
using ContinentOfJourney.Items.Accessories;
using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Accessories
{
    [AutoloadEquip(EquipType.Wings)]
    public class SacarbWings : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Equips;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(180, 9f, 2.5f);
            ItemID.Sets.CanGetPrefixes[Type] = false;
            base.SetStaticDefaults();
        }

        public override void ExSD()
        {
            Item.defense = 25;
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.accessory = true;
            Item.master = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.longInvince = true;
            player.noFallDmg = true;
            player.Lostbelt().LightofHorizon = true;
            player.Lostbelt().infiniteBreath = true;
            player.ignoreWater = true;
            player.accFlipper = true;
            player.buffImmune[BuffType<IcarusBuff>()] = true;
            player.buffImmune[BuffType<MonarchButterflyBuff>()] = true;
            player.buffImmune[BuffType<PlagueBuff>()] = true;
            player.buffImmune[BuffType<DivineFireBuff>()] = true;
        }
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.85f;
            ascentWhenRising = 0.35f;
            maxCanAscendMultiplier = 1.2f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.235f;
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            speed = 8.25f;
            acceleration = 1.2f;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<Altitude>().
                AddIngredient(ItemID.ArcticDivingGear).
                AddIngredient<EssenceofNothingness>(15).
                AddIngredient<CrownofSilveryLight>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
