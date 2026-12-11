using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.Diver
{

    [AutoloadEquip(EquipType.Head)]
    public class DiverHead : LostbeltArmor
    {
        public float DamageAdd = .05f;
        public float CritDamage = .05f;
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(23, 0);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<DiverBody>() && legs.type == ItemType<DiverLegs>();
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(DamageAdd.ToPercent());
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(CritDamage.ToPercent()).Value;
            player.Lostbelt().diverArmor = true;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += DamageAdd;
        }
    }
}
