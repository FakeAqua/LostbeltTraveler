using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.ExecutorVanillaHead
{
    [AutoloadEquip(EquipType.Head)]
    public class TitaniumHeadExecutor : LostbeltArmor
    {
        public float Damage = 0.12f;
        public int Crit = 12;
        public float CritDamage = 0.12f;
        public static int ShardDamage = 25;
        public override void ExSD()
        {
            Item.defense = 17;
            Item.SetUpRarityPrice(ItemRarityID.Pink);
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemID.TitaniumBreastplate && legs.type == ItemID.TitaniumLeggings;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%");
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crit;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(CritDamage.ToPercent(), ShardDamage).Value;
            player.armorEffectDrawShadow = true;
            player.Lostbelt().titaniumHeadExecutor = true;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.TitaniumBar, 13).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
