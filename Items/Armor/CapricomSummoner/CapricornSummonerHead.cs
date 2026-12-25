using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.CapricomSummoner
{
    [AutoloadEquip(EquipType.Head)]
    public class CapricornSummonerHead : LostbeltArmor
    {
        public int MinionSlot = 1;
        public float Damage = .15f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 10;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMelee.WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs("+" + MinionSlot, Damage.ToPercent());
        public override void UpdateEquip(Player player)
        {
            player.maxMinions += MinionSlot;
            player.GetDamage<SummonDamageClass>() += Damage;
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
                AddIngredient(ItemID.CapricornMask).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
