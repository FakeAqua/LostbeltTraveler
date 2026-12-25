using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Instances.Items;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.PlaguebringerRanger
{
    [AutoloadEquip(EquipType.Body)]
    public class PlaguebringerRangerBody : LostbeltArmor
    {
        public float Damage = .15f;
        public int Crit = 15;
        public float Ammo = .20f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesArms[Item.bodySlot] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%", Ammo.ToPercent());
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 26;
            Item.Lostbelt().drawBuffIcon = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMelee.WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RangedDamageClass>() += Damage;
            player.GetCritChance<RangedDamageClass>() += Crit;
            player.ammoCost80 = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 20).
                AddRecipeGroup(LostbeltRecipeGroup.AnyEvilScale, 10).
                AddIngredient(ItemID.BlackDye).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.TimelessTravelerRobe).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
