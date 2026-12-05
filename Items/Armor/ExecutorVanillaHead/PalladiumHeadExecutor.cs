using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.ExecutorVanillaHead
{
    [AutoloadEquip(EquipType.Head)]
    public class PalladiumHeadExecutor : LostbeltArmor
    {
        
        public float Damage = 0.10f;
        public int LifeRegen = 4;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), LifeRegen.ToLifeRegenFormat());
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemID.PalladiumBreastplate && legs.type == ItemID.PalladiumLeggings;
        }
        public override void ExSD()
        {
            Item.defense = 19;
            Item.SetUpRarityPrice(ItemRarityID.LightRed);
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.Lostbelt().lifeRegenPool += LifeRegen;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").Value;
            player.palladiumRegen = true;

        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.PalladiumBar, 10).
                AddTile(TileID.Anvils).
                Register();
        }
    }
}
