using LostbeltTraveler.Globals.Classes;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.Diver
{
    [AutoloadEquip(EquipType.Body)]
    public class DiverBody : LostbeltArmor
    {
        public float CritDamage = 5;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(CritDamage + "%");
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(23, 1);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += CritDamage;

        }

    }
}
