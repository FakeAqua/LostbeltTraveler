using LostbeltTraveler.Globals.Classes;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.ExecutorVanillaHead
{

    [AutoloadEquip(EquipType.Head)]
    public class OrichalcumHeadExecutor : LostbeltArmor
    {
        public float CritDamage = .20f;
        public float MoveSpeed = .20f;
        public override void ExSD()
        {
            Item.defense = 15;
            Item.SetUpRarityPrice(ItemRarityID.LightRed);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MoveSpeed.ToPercent());
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemID.OrichalcumBreastplate && legs.type == ItemID.OrichalcumLeggings;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += MoveSpeed;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(CritDamage.ToPercent()).Value;
            player.Lostbelt().critDamageExecutor += CritDamage;
            player.onHitPetal = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.OrichalcumBar, 10).
                AddTile(TileID.MythrilAnvil).
                Register();
        }

    }
}
