using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Armor.SaintChurch;
using LostbeltTraveler.Items.Materials;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.CielSet
{
    [AutoloadEquip(EquipType.Body)]
    public class CielArmorMiss : LostbeltArmor
    {
        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
                return;

            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
            int equipSlotLegs = Item.bodySlot;
            ArmorIDs.Body.Sets.HidesTopSkin[equipSlotLegs] = true;
            ArmorIDs.Body.Sets.HidesArms[equipSlotLegs] = true;
        }
        public override void ExSD()
        {
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.defense = Item.FastSetArmorDefense(180, 1);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
        }
        public override void UpdateEquip(Player player)
        {
            player.Lostbelt().ignoreDefense = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<SaintChurchBody>().
                AddIngredient<CrownofSilveryLight>(10).
                AddIngredient<EssenceofNothingness>(10).
                AddIngredient<EssenceofDeath>(10).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
