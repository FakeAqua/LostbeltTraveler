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
    public class CastoriaItem : LostbeltPetItem
    {
        public override int PetProjType => ProjectileType<CastoriaProj>();
        public override int PetBuffType => BuffType<CastoriaBuff>();
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.StardustFancy);
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            List<SideTextPanelData> list = [];
            string[] textBundle = this.GetLocalization("FlavorTooltip").Value.Split('\n');
            for (int i = 0; i < textBundle.Length; i++)
            {
                list.Add(new SideTextPanelData(new(Mod, "FlavorTooltip" + i, textBundle[i]), 1));
            }
            SideTextPanelMethods.DrawSideTextEdgePanel(lines, list, x, y, Color.DarkSlateBlue, true, .85f, Color.RoyalBlue * .7f, Color.LightSkyBlue, 0, true);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 15).
                AddIngredient(ItemID.JungleRose).
                DisableDecraft().
                AddTile(TileID.Loom).
                Register();
        }

    }
}
