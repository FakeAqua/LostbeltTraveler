using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.CapricomSummoner
{
    [AutoloadEquip(EquipType.Legs)]
    public class CapricornSummonerLegs : LostbeltArmor
    {
        public int MinionSlot = 1;
        public float Damage = .15f;
        public float BonusDamage = .20f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
            this.GetLocalization("SetBonus");
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMelee.WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs("+" + MinionSlot, Damage.ToPercent());
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 12;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(BonusDamage.ToPercent()).Value;
            player.GetDamage<SummonDamageClass>() += BonusDamage;

        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == ItemType<CapricornSummonerHead>() && body.type == ItemType<CapricornSummonerBody>() && legs.type == Type;
        }

        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 20).
                AddIngredient(ItemID.FallenStar, 5).
                AddIngredient(ItemID.SilverDye).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.CapricornTail).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
