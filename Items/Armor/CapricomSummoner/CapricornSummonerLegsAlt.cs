using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.CapricomSummoner
{
    [AutoloadEquip(EquipType.Legs)]
    public class CapricornSummonerLegsAlt : LostbeltArmor
    {
        public int MinionSlot = 1;
        public float Damage = .15f;
        public int ReduceSlot = 3;
        public float ReduceDamage = .2f;
        public float BonusDamage = .15f;
        public int SentrySlot = 3;
        public float WhipSpeed = 1.20f;
        public float WhipRange = 1.3f;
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

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), "-" + ReduceSlot);
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 12;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<SummonDamageClass>() += Damage;
            player.GetDamage<MeleeDamageClass>() *= ReduceDamage;
            player.GetDamage<MagicDamageClass>() *= ReduceDamage;
            player.GetDamage<RangedDamageClass>() *= ReduceDamage;
            player.GetDamage<ExecutorDamageClass>() *= ReduceDamage;
            player.maxMinions -= ReduceSlot;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs
                (BonusDamage.ToPercent(), WhipSpeed + "x", WhipRange + "x", "+" + SentrySlot);
            player.GetDamage<SummonDamageClass>() += BonusDamage;
            player.GetAttackSpeed<SummonMeleeSpeedDamageClass>() *= WhipSpeed;
            player.whipRangeMultiplier *= WhipRange;
            player.maxTurrets += SentrySlot;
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
