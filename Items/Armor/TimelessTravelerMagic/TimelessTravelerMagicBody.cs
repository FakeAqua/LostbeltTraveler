using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Instances.Items;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.TimelessTravelerMagic
{
    [AutoloadEquip(EquipType.Body)]
    internal class TimelessTravelerMagicBody : LostbeltArmor
    {
        public int Crit = 10;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesArms[Item.bodySlot] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Crit + "%");
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 26;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<MagicDamageClass>() += Crit;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMelee.WanderingMeleeHead.ExModify(Item, tooltips);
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
