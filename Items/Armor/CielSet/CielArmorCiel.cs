using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Armor.SaintChurch;
using LostbeltTraveler.Items.Materials;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.CielSet
{
    [AutoloadEquip(EquipType.Legs)]
    public class CielArmorCiel : LostbeltArmor
    {
        public float CritDamage = .25f;
        public float ExtraCritDamage = .25f;
        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
                return;
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
            int equipSlotLegs = Item.legSlot;
            ArmorIDs.Legs.Sets.HidesBottomSkin[equipSlotLegs] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(CritDamage.ToPercent(), ExtraCritDamage.ToPercent());
        public override void ExSD()
        {
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.defense = Item.FastSetArmorDefense(180, 2);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
        }
        public override void UpdateEquip(Player player)
        {
            if (player.statLife < player.statLifeMax2 / 2f)
                return;
            player.Lostbelt().critDamageExecutor += CritDamage;
            if (player.statLife == player.statLifeMax2)
                player.Lostbelt().critDamageExecutor += ExtraCritDamage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<SaintChurchLegs>().
                AddIngredient<CrownofSilveryLight>(10).
                AddIngredient<EssenceofNothingness>(10).
                AddIngredient<EssenceofDeath>(10).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
