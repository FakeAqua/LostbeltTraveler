using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Projs.Executor.Caster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Executor.Caster
{
    public class HellfireBlossomCane:ExecutorWeaponClass
    {
        public override ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.Caster;
        public override int ExecutionProgress => 20;
        public override void ExSD()
        {
            Item.damage = 23;
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.SetUpNoUseGraphicItem(true);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 10;
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileType<HellfireBlossomCaneHeldProj>();
        }
        public override bool CanShoot(Player player)
        {
            return base.CanShoot(player);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
        public override void HoldItem(Player player)
        {
            base.HoldItem(player);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.WandofFrosting).
                AddIngredient(ItemID.Fireblossom, 5).
                AddTile(TileID.Anvils).
                Register();
        }
    }
}
