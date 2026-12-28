using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.Interfaces;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Projs.Executor.ColdSteel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Executor.ColdSteel
{
    public class BloodMoonMachet : ExecutorWeaponClass, IOverrideInventoryDraw
    {
        public override int ExecutionProgress => 20;
        public override ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.ColdSteel;
        public bool Reverse = false;
        public override void ExSSD()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.damage = 20;
            Item.useTime = Item.useAnimation = 20;
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.shoot = ProjectileType<BloodMoonMachetHeldProj>();
            Item.shootSpeed = 16f;
            Item.useStyle = ItemUseStyleID.Swing;

        }
        public override bool CanShoot(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool exe = player.GetExecutionSrike();
            if (exe)
            {
                player.Lostbelt().ExecutionBuffTimeStored.TryAdd(Type, GetSeconds(10));
                player.RemoveExecutionProgress(Type);
            }
            Vector2 dir = (player.LocalMouseWorld() - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            proj.Lostbelt().HasExecutionMechanic = true;
            if (player.Lostbelt().ExecutionBuffTimeStored.TryGetValue(Type, out int value))
                proj.Lostbelt().ExecutionStrike = true;
            ((BloodMoonMachetHeldProj)proj.ModProjectile).TargetRotation = dir.ToRotation();
            ((BloodMoonMachetHeldProj)proj.ModProjectile).Flip = Reverse;
            Reverse = !Reverse;

            return false;
        }
    }
}
