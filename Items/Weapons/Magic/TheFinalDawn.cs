using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Projs.Magic;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class TheFinalDawn : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        /// <summary>
        /// 在SSD里注册
        /// <br>如果需要插补字符串，再手动操作</br>
        /// </summary>
        public LocalizedText PanelTooltip { get; private set; }

        public override void SetStaticDefaults()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Solar);
            PanelTooltip = this.GetLocalization("PanelTooltip");
        }
        public override void ExSD()
        {
            Item.damage = 456;
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Purple);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.useTime = Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = .5f;
            Item.shootSpeed = 16f;
            Item.mana = 60;
            Item.shoot = ProjectileType<TheFinalDawnHeldProj>();
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            string title = GetInstance<TheFinalDawnBuff>().GetLocalizedValue("DisplayName");
            List<SideTextPanelData> list =
                [
                new SideTextPanelData(new TooltipLine(Mod, "PanelTitle",title) {OverrideColor = Color.White},1,TextureAssets.Buff[BuffType <TheFinalDawnBuff>()].Value)
                ];
            string detailText = this.GetLocalizedValue("PanelTooltip");
            string[] textbundle = detailText.Split('\n');
            for (int i = 0; i < textbundle.Length; i++)
            {
                list.Add(new SideTextPanelData(new TooltipLine(Mod, "PanelDescription" + i, textbundle[i]), 1));
            }
            if (Item.IsBestPrefix())
                SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, Color.DarkOrange, bgC: Color.OrangeRed, edgeC: Color.LightGoldenrodYellow, useShinyBorder: true);
            else
                SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, Color.DarkOrange);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
    }
}
