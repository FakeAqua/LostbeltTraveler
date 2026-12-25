using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Instances.Items;
using LostbeltTraveler.Items.Armor.WanderingMelee;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.TimelessTravelerMagic
{
    [AutoloadEquip(EquipType.Legs)]
    public class TimelessTravelerMagicLegs : LostbeltArmor
    {
        public float Daamge = .3f;
        public float MoveSpeed = .2f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[Item.legSlot] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Daamge.ToPercent(), MoveSpeed.ToPercent());
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 18;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MagicDamageClass>() += Daamge;
            player.moveSpeed += MoveSpeed;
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
