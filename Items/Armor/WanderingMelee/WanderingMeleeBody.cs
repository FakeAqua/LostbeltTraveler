using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.WanderingMelee
{
    [AutoloadEquip(EquipType.Body)]
    public class WanderingMeleeBody : LostbeltArmor
    {
        public float Damage = .24f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent());
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesArms[Item.bodySlot] = true;
        }
        public override void ExSD()
        {

            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 35;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += Damage;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 20).
                AddIngredient(ItemID.Firefly, 3).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.RoninShirt).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
