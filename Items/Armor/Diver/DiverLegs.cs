using LostbeltTraveler.Globals.Classes;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.Diver
{
    [AutoloadEquip(EquipType.Legs)]
    public class DiverLegs : LostbeltArmor
    {
        public float CritChance = .15f;
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(23, 2);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(CritChance.ToPercent());
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += CritChance;
        }
    }
}
