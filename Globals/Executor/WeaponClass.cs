using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Executor
{

    public abstract class ExecutorWeaponClass : ModItem, ILocalizedModType
    {
        protected struct ColorStructe(bool useShinyBorder = false, Color bgC = default, Color titleC = default, Color egC = default)
        {

            public bool UseShinyBorder = useShinyBorder;
            public Color BgC = bgC;
            public Color EgC = egC;
            public Color TitleC = titleC;
        }
        public override string Texture => $"LostbeltTraveler/Assets/Texture/Items/Weapons/{GetType().Name}";
        /// <summary>
        /// 该武器处决攻击时的射弹
        /// 实际上只有一个标记，而且用于默认Shoot的直接作用
        /// 连我自己大部分情况下都不会直接用这个字段
        /// </summary>
        public virtual int ExecutionProj => -1;
        public new string LocalizationCategory => $"Weapons.Executor";
        /// <summary>
        /// 代行者的武器类型
        /// 划分为五种：投掷品、不脱手冷兵器、热武器、魔术载体和仆从
        /// </summary>
        public virtual ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.Misc;
        public override bool WeaponPrefix() => true;
        public override bool RangedPrefix() => false;
        public virtual int ExecutionProgress => 10;
        public virtual float ExecutionStrikeDamageMult => 1.0f;
        public virtual int SupportWeaponBuff => -1;
        protected virtual ColorStructe ShinyColorStruct => new ColorStructe();
        /// <summary>
        /// 在SSD里注册
        /// <br>如果需要插补字符串，再手动操作</br>
        /// </summary>
        public LocalizedText StrikeTooltips { get; private set; }
        public virtual bool BlockTextboxDetail()
        {
            return false;
        }
        public override void SetStaticDefaults()
        {
            ExSSD();
            StrikeTooltips = this.GetLocalization("ExecutionStrike");
            LostbeltList.ExecuteRequests.Add(Type, ExecutionProgress);
            LostbeltList.ExecutorTypes.Add(Type, ExecutorWeaponType);
            if (ExecutorWeaponType == ExecutorWeaponType.Caster)
                ScarletItemIDSets.ForceToTacticalExecute[Type] = true;
            if (ExecutorWeaponType == ExecutorWeaponType.Assistance)
                ScarletItemIDSets.ForceToAutomaticExecute[Type] = true;

        }
        public virtual void ExSSD()
        {
        }
        public override void SetDefaults()
        {
            Item.width = Item.height = 16;
            Item.DamageType = ExecutorDamageClass.Instance;
            Item.Lostbelt().CanDrawIcon = true;
            ExSD();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {

            if (Item.GetGlobalItem<ExecutorGlobalItem>().ExecutionDamageMult != 1 && damage > 0 && player.GetExecutionSrike())
            {
                damage = (int)(damage * ExecutionStrikeDamageMult * (Item.GetGlobalItem<ExecutorGlobalItem>().ExecutionDamageMult));
            }
            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //初始化。
            bool useExecution = player.GetExecutionSrike();
            int projID = Item.Lostbelt().ExecutionProj != -1 && useExecution ? Item.Lostbelt().ExecutionProj : type;
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, projID, damage, knockback, player.whoAmI);
            proj.Lostbelt().HasExecutionMechanic = true;
            if (useExecution)
            {
                proj.Lostbelt().ExecutionStrike = true;
                player.RemoveExecutionProgress(Type);
                player.Lostbelt().tacticalExecutionInputCache = 0;
            }
            return false;
        }
        public virtual bool PrePreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            return true;
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            if (!PrePreDrawTooltip(lines, ref x, ref y))
                return base.PreDrawTooltip(lines, ref x, ref y);
            if (!BlockTextboxDetail())
            {
                ApplyExecutionTooltips(lines, ref x, ref y);
                //SetStrikeTooltips(lines, ref x, ref y);
            }
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public virtual void ApplyExecutionTooltips(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y, params object[] args)
        {
            SetStrikeTooltips(lines, ref x, ref y, args);
        }
        public void SetStrikeTooltips(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y, params object[] args)
        {
            string detailText = this.GetLocalization("ExecutionStrike").Value;
            if (args.Length > 0)
            {
                detailText = detailText.ToFormatValue(args);
            }
            int requirements = Math.Max(0, ExecutionProgress);
            int curRequirement = Main.LocalPlayer.Lostbelt().ExecutionListStored.TryGetValue(Type, out float value) ? (int)value : 0;
            string progressText = ExecutorDamageClass.Instance.GetLocalizationKey("Progress").ToLangValue().ToFormatValue(curRequirement, requirements);
            string titleText = ExecutorDamageClass.Instance.GetLocalizationKey("StrikeTitle").ToLangValue();
            Color c = Color.DarkRed;
            Texture2D supportTex = null;
            if (SupportWeaponBuff != -1 && ExecutorWeaponType == ExecutorWeaponType.Assistance)
            {
                titleText = Mod.GetLocalizationKey("Buffs." + Name + "Buff.DisplayName").ToLangValue();
                c = Color.DarkSlateBlue;
                supportTex = TextureAssets.Buff[SupportWeaponBuff].Value;
            }
            TooltipLine titleLine = new TooltipLine(Mod, "StrikeTitle", titleText);
            List<SideTextPanelData> list =
                [
                new SideTextPanelData(titleLine,1,supportTex),
                    ];
            string[] textBundle = detailText.Split('\n');
            for (int i = 0; i < textBundle.Length; i++)
            {
                list.Add(new(new(Mod, "StrikeTooltip" + i, textBundle[i]), 1));
            }
            list.Add(new SideTextPanelData(new TooltipLine(Mod, "ExecutionNumberName", "\n" + progressText)));
            if (ShinyColorStruct.UseShinyBorder)
            {
                if (Item.IsBestPrefix())
                    SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, ShinyColorStruct.TitleC, bgC: ShinyColorStruct.BgC, edgeC: ShinyColorStruct.EgC, useShinyBorder: true);
                else
                    SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, c);
            }
            else
                SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, c);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!BlockTextboxDetail())
            {
                int executionProgressIndex = tooltips.FindIndex(line => line.Name == "ItemName" && line.Mod == "Terraria");

                string categoryText = ExecutorDamageClass.Instance.GetLocalizationKey($"WeaponType.{ExecutorWeaponType}").ToLangValue();
                var categoryLine = new TooltipLine(Mod, "ExecutorWeaponType", ">" + categoryText)
                {
                    OverrideColor = Color.LightGoldenrodYellow
                };
                tooltips.Insert(executionProgressIndex + 1, categoryLine);
            }
            ExModifyTooltips(tooltips);
        }
        public virtual void ExModifyTooltips(List<TooltipLine> tooltips)
        {

        }
        public virtual void ExSD() { }
    }
}
