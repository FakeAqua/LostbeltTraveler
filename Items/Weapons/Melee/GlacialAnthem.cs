using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Projs.Melee;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class GlacialAnthem : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Frost);
        }
        public override void ExSD()
        {
            Item.damage = 444;
            Item.useTime = Item.useAnimation = 30;
            Item.SetUpNoUseGraphicItem(false);
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.shootSpeed = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3;
            Item.shoot = ProjectileType<GlacialAnthemProj>();
            Item.UseSound = null;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ScarletSound(LostbeltSoundAssets.Misc_KnifeToss, position, 1f, 1, 0.4f, 0.1f, 1);
            return true;
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            //string description = GetInstance<TerraFlamethrowerBuff>().GetLocalizedValue("Description");
            string title = GetInstance<GlacialAnthemBuff>().GetLocalizedValue("DisplayName");
            List<SideTextPanelData> list =
                [
                new SideTextPanelData(new TooltipLine(Mod, "PanelTitle",title) {OverrideColor = Color.White},1,BuffType<GlacialAnthemBuff>()),
                ];
            string detailText = this.GetLocalizationKey("BuffDescription").ToLangValue();
            string[] textbundle = detailText.Split('\n');
            for (int i = 0; i < textbundle.Length; i++)
            {
                list.Add(new SideTextPanelData(new TooltipLine(Mod, "PanelDescription" + i, textbundle[i]), 1));
            }
            if (Item.IsBestPrefix())
                SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, Color.RoyalBlue, bgC: Color.DodgerBlue, edgeC: Color.LightBlue, useShinyBorder: true);
            else
                SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, Color.RoyalBlue);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.NorthPole).
                AddIngredient<EssenceofMatter>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
