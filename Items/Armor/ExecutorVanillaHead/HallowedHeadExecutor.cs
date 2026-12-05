using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.ExecutorVanillaHead
{
    [AutoloadEquip(EquipType.Head)]
    public class HallowedHeadExecutor : LostbeltArmor
    {
        public float Damage = .10f;
        public float Crti = 10;
        public float CritDamage = .10f;
        public override void ExSD()
        {
            Item.defense = 16;
            Item.SetUpRarityPrice(ItemRarityID.Pink);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crti + "%", CritDamage.ToPercent());
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemID.HallowedPlateMail && legs.type == ItemID.HallowedGreaves;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").Value;
            //神了瑞德
            player.onHitDodge = true;
            player.armorEffectDrawShadow = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crti;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.HallowedBar, 12).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
