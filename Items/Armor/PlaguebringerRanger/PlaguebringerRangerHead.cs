using ContinentOfJourney.Buffs;
using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.PlaguebringerRanger
{
    [AutoloadEquip(EquipType.Head)]
    public class PlaguebringerRangerHead : LostbeltArmor
    {
        public float Damage = .2f;
        public int Crit = 8;
        public int BonusCrit = 10;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
            ArmorIDs.Head.Sets.PreventBeardDraw[Item.headSlot] = true;
            this.GetLocalization("SetBonus");
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%");
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 12;
            Item.Lostbelt().drawBuffIcon = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RangedDamageClass>() += Damage;
            player.GetCritChance<RangedDamageClass>() += Crit;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMelee.WanderingMeleeHead.ExModify(Item, tooltips);
        }

        public override void UpdateArmorSet(Player player)
        {
            player.buffImmune[BuffID.Venom] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffType<PlagueBuff>()] = true;
            player.GetCritChance<RangedDamageClass>() += BonusCrit;
            player.Lostbelt().plagurbringerRanger = true;
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(BonusCrit + "%");
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<PlaguebringerRangerBody>() && legs.type == ItemType<PlaguebringerRangerLegs>();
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
