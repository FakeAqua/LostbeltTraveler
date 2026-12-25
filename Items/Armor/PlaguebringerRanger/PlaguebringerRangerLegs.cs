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
    [AutoloadEquip(EquipType.Legs)]
    public class PlaguebringerRangerLegs : LostbeltArmor
    {
        public int Crit = 5;
        public float MoveSpeed = .20f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[Item.legSlot] = true;

        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Crit + "%", MoveSpeed.ToPercent());
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 19;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<RangedDamageClass>() += Crit;
            player.moveSpeed += MoveSpeed;
            Item.Lostbelt().drawBuffIcon = true;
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
                AddIngredient(ItemID.TimelessTravelerBottom).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }

    }
}
