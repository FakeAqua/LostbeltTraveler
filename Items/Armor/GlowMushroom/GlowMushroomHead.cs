using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.GlowMushroom
{

    [AutoloadEquip(EquipType.Head)]
    public class GlowMushroomHead : LostbeltArmor
    {
        public int Crit = 5;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }
        public override void ExSD()
        {
            Item.defense = 2;
            Item.SetUpRarityPrice(ItemRarityID.Green);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Crit + "%");
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += "\n" + this.GetLocalization("SetBonus").Value;
            player.Lostbelt().raincoatExecutor = true;
            if (player.velocity.LengthSquared() > 2.5f * 2.5f && player.miscCounter % 3 == 0)
            {
                Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.GlowingMushroom, player.velocity.X / 8f, player.velocity.Y / 8f);
                d.noGravity = true;
            }
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<GlowMushroomBody>() && legs.type == ItemType<GlowMushroomLegs>();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<ExecutorDamageClass>() += Crit;
            player.AddBuff(BuffID.NightOwl, 60);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.GlowingMushroom, 15).
                AddTile(TileID.WorkBenches).
                Register();
        }
    }
}
