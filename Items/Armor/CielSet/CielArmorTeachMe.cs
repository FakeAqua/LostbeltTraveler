using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Items.Armor.SaintChurch;
using LostbeltTraveler.Items.Materials;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.CielSet
{
    [AutoloadEquip(EquipType.Head)]
    public class CielArmorTeachMe : LostbeltArmor
    {
        public float Damage = .20f;
        public float CritDamage = .20f;
        public int Crit = 20;
        public float Speed = .3f;
        public static float Chance = .5f;
        public static int ClearCounts = 3;
        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
                return;

            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
            int equipSlotLegs = Item.headSlot;
            ArmorIDs.Head.Sets.DrawHead[equipSlotLegs] = false;
            this.GetLocalization("SetBonus");
            this.GetLocalization("PanelTooltips");
        }
        public override void ExSD()
        {
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.defense = Item.FastSetArmorDefense(180);
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<CielArmorMiss>() && legs.type == ItemType<CielArmorCiel>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += this.GetLocalization("SetBonus").WithFormatArgs(Damage.ToPercent(), Crit + "%", CritDamage.ToPercent(), Chance.ToPercent(), ClearCounts, Speed.ToPercent()).Value;
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crit;
            player.Lostbelt().critDamageExecutor += CritDamage;
            player.Lostbelt().cielSet = true;
            player.Lostbelt().cielImmnuity = true;
            if (!player.HasBuff<BlackKeyExecutionBuff>())
                player.Lostbelt().ExecutionSpeed += Speed;
            if (player.HeldItem.CountsAsClass<RangedDamageClass>())
            {
                player.GetAttackSpeed<RangedDamageClass>() += player.Lostbelt().critDamageExecutor;
            }
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            Item.FastSetUp(lines, x, y, Color.White, Color.Lerp(Color.Black, Color.DarkCyan, .85f), Color.Lerp(Color.Black, Color.Cyan, .5f), Color.White, drawShinyTextbox: true, args: "[i:RangerEmblem]");
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
        }
        public override void UpdateEquip(Player player)
        {
            player.Lostbelt().cielInstantKill = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<SaintChurchHead>().
                AddIngredient<CrownofSilveryLight>(10).
                AddIngredient<EssenceofNothingness>(10).
                AddIngredient<EssenceofDeath>(10).
                AddTile(FinalAnvilTile).
                Register();
        }

    }
}
