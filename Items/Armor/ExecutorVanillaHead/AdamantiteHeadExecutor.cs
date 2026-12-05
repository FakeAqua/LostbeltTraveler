using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.ExecutorVanillaHead
{
    [AutoloadEquip(EquipType.Head)]
    public class AdamantiteHeadExecutor : LostbeltArmor
    {
        public float Damage = 0.07f;
        public float CritDamage = 0.14f;
        public float Crit = 7;
        public static int StrikeChance = 2;
        public static int ThunderDamage = 60;
        public static int ThunderCount = 8;
        public static int ThunderCritChance = 4;
        public override void ExSD()
        {
            Item.defense = 18;
            Item.SetUpRarityPrice(ItemRarityID.Pink);
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemID.AdamantiteBreastplate && legs.type == ItemID.AdamantiteLeggings;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%");
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crit;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(CritDamage.ToPercent(), StrikeChance, ThunderCount, ThunderDamage, ThunderCritChance).Value;
            player.armorEffectDrawShadow = true;
            player.Lostbelt().adamantiteHeadExecutor = true;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.AdamantiteBar, 13).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
