using LostbeltTraveler.Buffs.Pets;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Projs.Pets;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Pets
{
    public class LouhiItem : LostbeltPetItem
    {
        public override int PetProjType => ProjectileType<LouhiProj>();
        public override int PetBuffType => BuffType<LouhiBuff>();
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Frost);
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            List<SideTextPanelData> list = [];
            string[] textBundle = this.GetLocalization("FlavorTooltip").Value.Split('\n');
            for (int i = 0; i < textBundle.Length; i++)
            {
                list.Add(new SideTextPanelData(new(Mod, "FlavorTooltip" + i, textBundle[i]), 1));
            }
            SideTextPanelMethods.DrawSideTextEdgePanel(lines, list, x, y, Color.RoyalBlue, true, .85f, Color.RoyalBlue * .7f, Color.LightSkyBlue, 0, true);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Bird).
                AddIngredient(ItemID.GlassLamp).
                DisableDecraft().
                AddTile(TileID.Anvils).
                Register();
        }

    }
}
