using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Items.Armor.WanderingMelee;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.TimelessTravelerMagic
{
    [AutoloadEquip(EquipType.Head)]
    public class TimelessTravelerMagicHead : LostbeltArmor
    {
        public float BonusManaCost = .1f;
        public int MaxMana = 40;
        public float ManaCost = .13f;
        public float Damage = .1f;
        public int Crit = 10;
        public override void SetStaticDefaults()
        {
            this.GetLocalization("SetBonus");
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
            ArmorIDs.Head.Sets.PreventBeardDraw[Item.headSlot] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs("+" + MaxMana, ManaCost.ToPercent(), Damage.ToPercent(), Crit + "%");
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 12;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMeleeHead.ExModify(Item, tooltips);
        }
        public override void UpdateArmorSet(Player player)
        {
            player.manaCost -= BonusManaCost;
            player.setBonus += this.GetLocalization("SetBonus").WithFormatArgs(BonusManaCost.ToPercent());
            player.Lostbelt().timelessTravelerMagic = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.manaCost -= ManaCost;
            player.GetDamage<MagicDamageClass>() += Damage;
            player.GetCritChance<MagicDamageClass>() += Crit;
            player.statManaMax2 += MaxMana;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<TimelessTravelerMagicBody>() && legs.type == ItemType<TimelessTravelerMagicLegs>();
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 10).
                AddIngredient(ItemID.Bone, 10).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.TimelessTravelerHood).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
