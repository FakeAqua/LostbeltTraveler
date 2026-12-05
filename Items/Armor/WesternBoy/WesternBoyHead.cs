using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Instances.Items;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.WesternBoy
{

    [AutoloadEquip(EquipType.Head)]
    public class WesternBoyHead : LostbeltArmor
    {
        public static int RevolerDamage = 40;
        public float Damage = .05f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }
        public override void ExSD()
        {
            Item.defense = 5;
            Item.SetUpRarityPrice(ItemRarityID.Orange);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent());
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<WesternBoyBody>() && legs.type == ItemType<WesternBoyLegs>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").Value;
            player.Lostbelt().cowboyExecutor = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 10).
                AddRecipeGroup(LostbeltRecipeGroup.AnyEvilScale, 5).
                AddTile(TileID.Hellforge).
                Register();
        }
    }
}
