using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Armor.RedDragonKnight;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.DragonHunter
{
    [AutoloadEquip(EquipType.Head)]
    public class DragonHunterHead : LostbeltArmor
    {
        public static int Defense = 158;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.ScarletRed);
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Purple);
            Item.defense = Item.FastSetArmorDefense(Defense);
        }
        public float Damage = .20f;
        public int SummonerMinionSlot = 1;
        public int SummonerSentrySlot = 1;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent());
        public override void UpdateEquip(Player player)
        {
            if (player.Lostbelt().dragonHunter && player.Lostbelt().dragonHunterBan)
                return;
            player.GetDamage<ExecutorDamageClass>() += Damage;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.LocalPlayer.Lostbelt().dragonHunter && Main.LocalPlayer.Lostbelt().dragonHunterBan)
            {
                tooltips.RemoveAll((line) => line.Mod == "Terraria" && line.Name != "Tooltip0" && line.Name.StartsWith("Defense") && (line.Name.Contains("Defense") || line.Name.Contains("Tooltip")));
                TooltipLine getTooltip = tooltips.FirstOrDefault((x) => x.Name == "Tooltip0" && x.Mod == "Terraria");
                string formateText = this.GetLocalization("BanningTooltip").Value;
                Color overrideColor = Color.Red;
                if (getTooltip is not null)
                {
                    getTooltip.Text = formateText;
                    getTooltip.OverrideColor = overrideColor;
                }
            }
        }
        public override void UpdateInventory(Player player)
        {
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<DragonHunterBody>() && legs.type == ItemType<DragonHunterLegs>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.Lostbelt().dragonHunter = true;
            string tooltip = player.Lostbelt().dragonHunterIndex switch
            {
                1 => MeleeTooltips(),
                2 => RangedTooltip(),
                3 => MageTooltips(),
                4 => SummonerTooltips(),
                _ => ExecutorTooltip(),
            };
            if (player.HeldItem.CountsAsClass<MeleeDamageClass>())
            {
                tooltip = MeleeTooltips();
                player.Lostbelt().dragonHunterBan = true;
                player.statDefense -= Defense;
                MeleeBonus(player);
            }
            if (player.HeldItem.CountsAsClass<RangedDamageClass>())
            {
                tooltip = RangedTooltip();
                player.Lostbelt().dragonHunterBan = true;
                player.statDefense -= Defense;
                RangedBonus(player);

            }
            if (player.HeldItem.CountsAsClass<MagicDamageClass>())
            {
                tooltip = MageTooltips();
                player.Lostbelt().dragonHunterBan = true;
                player.statDefense -= Defense;
                MageBonus(player);
            }
            if (player.HeldItem.CountsAsClass<SummonDamageClass>())
            {
                tooltip = SummonerTooltips();
                player.Lostbelt().dragonHunterBan = true;
                player.statDefense -= Defense;
                //player.statDefense += SummonDefense;
                //player.GetDamage<ExecutorDamageClass>() += SummonDamage;
                //player.GetAttackSpeed<SummonMeleeSpeedDamageClass>() += SummonWhipSpeed;
                //player.whipRangeMultiplier += SummonWhipRange;
                //player.maxMinions += SummonMinion;
                //player.maxTurrets += SummonSentry;

                SummonerBonus(player);
            }
            if (player.HeldItem.CountsAsClass<ExecutorDamageClass>())
            {
                tooltip = ExecutorTooltip();
                player.Lostbelt().critDamageExecutor += ExecutorCritDamage;
            }
            string oriSett = this.GetLocalization("SetBonus").WithFormatArgs(SummonerMinionSlot).Value;
            if ((!player.Lostbelt().dragonHunterBan && !Main.keyState.PressingAlt()) || (player.Lostbelt().dragonHunterBan && Main.keyState.PressingAlt()))
            {
                player.setBonus += "\n" + oriSett;
            }
            if (!player.Lostbelt().dragonHunterBan && Main.keyState.PressingAlt())
            {
                tooltip = MeleeTooltips() + '\n' + RangedTooltip() + '\n' + MageTooltips() + '\n' + SummonerTooltips() + '\n' + ExecutorTooltip();
                player.setBonus += '\n' + tooltip;
            }
            if (player.Lostbelt().dragonHunterBan && !Main.keyState.PressingAlt())
            {
                player.setBonus += "\n" + tooltip;
            }
        }
        #region 近战加成
        public int MeleeDefense = 160;
        public float MeleeDamage = .35f;
        public int MeleeCrit = 30;
        public float MeleeAttackSpeed = .45f;
        public void MeleeBonus(Player player)
        {
            player.statDefense += MeleeDefense;
            player.GetDamage<ExecutorDamageClass>() += MeleeDamage;
            player.GetCritChance<ExecutorDamageClass>() += MeleeCrit;
            player.GetAttackSpeed<MeleeDamageClass>() += MeleeAttackSpeed;

        }

        public string MeleeTooltips()
        {
            string toolips = this.GetLocalization("MeleeBonus").WithFormatArgs(
               $"[i:WarriorEmblem]", MeleeDefense, MeleeDamage.ToPercent(), MeleeCrit + "%", MeleeAttackSpeed.ToPercent()).Value;
            return toolips;
        }
        #endregion
        #region 远程加成
        public int RangedDefense = 150;
        public float RangedDamageMult = 1.35f;
        public int RangedCrit = 100;
        public void RangedBonus(Player p)
        {
            p.statDefense += RangedDefense;
            p.GetDamage<ExecutorDamageClass>() *= RangedDamageMult;
            p.GetCritChance<ExecutorDamageClass>() += RangedCrit;

        }
        public string RangedTooltip()
        {
            string toolips = this.GetLocalization("RangedBonus").WithFormatArgs(
                $"[i:RangerEmblem]", RangedDefense, RangedDamageMult + "x", RangedCrit + "%").Value;
            return toolips;
        }

        #endregion
        #region 魔法加成
        public int MageDefense = 140;
        public float MageDamage = .6f;
        public int MageCrit = 30;
        public float ManaCost = .3f;
        public int MaxMana = 60;
        public void MageBonus(Player player)
        {
            player.statDefense += MageDefense;
            player.GetDamage<ExecutorDamageClass>() += MageDamage;
            player.GetCritChance<ExecutorDamageClass>() += MageCrit;
            player.statManaMax2 += MaxMana;
            player.manaCost -= ManaCost;
        }
        public string MageTooltips()
        {
            string toolips = this.GetLocalization("MagicBonus").WithFormatArgs(
                $"[i:SorcererEmblem]", MageDefense, MageDamage.ToPercent(),
                MageCrit + "%", ManaCost.ToPercent(), MaxMana).Value;
            return toolips;
        }
        #endregion
        #region 召唤加成
        public int SummonDefense = 130;
        public float SummonWhipSpeed = 1;
        public float SummonWhipRange = 1;
        public float SummonDamage = .3f;
        public int SummonMinion = 5;
        public int SummonSentry = 1;
        public void SummonerBonus(Player player)
        {
            player.statDefense += SummonDefense;
            player.GetDamage<ExecutorDamageClass>() += SummonDamage;
            player.GetAttackSpeed<SummonMeleeSpeedDamageClass>() += SummonWhipSpeed;
            player.whipRangeMultiplier += SummonWhipRange;
            player.maxMinions += SummonMinion;
            player.maxTurrets += SummonSentry;

        }
        public string SummonerTooltips()
        {
            string toolips = this.GetLocalization("SummonBonus").WithFormatArgs(
                $"[i:SummonerEmblem]", SummonDefense, SummonDamage.ToPercent(),
                SummonWhipRange.ToPercent(), SummonWhipSpeed.ToPercent(), "+" + SummonMinion, "+" + SummonSentry
                ).Value;
            return toolips;
        }
        #endregion
        #region 代行者加成
        public float ExecutorCritDamage = .3f;
        public string ExecutorTooltip()
        {
            string toolips = this.GetLocalization("ExecutorBonus").WithFormatArgs(
                $"[i:LostbeltTraveler/EmblemExecutor]", ExecutorCritDamage.ToPercent()).Value;
            return toolips;
        }

        #endregion
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<RedDragonKnightHead>().
                AddIngredient<SunlightGel>(4).
                AddIngredient<EssenceofTime>(4).
                AddIngredient<EssenceofLife>(4).
                AddIngredient<EssenceofMatter>(4).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
