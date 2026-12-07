using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Melee;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class Hypnagogia : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override void SetStaticDefaults()
        {
            LostbeltMethods.ShimmerTo(ItemID.Starfury, Type);
        }
        public override void ExSD()
        {
            Item.damage = 164;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.Lostbelt().drawFlavorTooltip = true;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<HypnagogiaHeldProj>();
            Item.shootsEveryUse = true;
        }
        public override void UseAnimation(Player player)
        {
        }
        public override void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox)
        {
            base.UseItemHitbox(player, ref hitbox, ref noHitbox);
        }
        public override bool? CanHitNPC(Player player, NPC target)
        {
            return base.CanHitNPC(player, target);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ScarletSound(SoundID.DD2_FlameburstTowerShot, position, 1, 1, .3f, .1f);
            float adjustedItemScale = player.GetAdjustedItemScale(Item); // Get the melee scale of the player and item.
            Projectile.NewProjectile(source, player.MountedCenter, new Vector2(player.direction, 0f), type, damage, knockback, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, adjustedItemScale);
            NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI); // Sync the changes in multiplayer.
            float beginXPos = Lerp(player.Center.X + player.direction * 10, player.LocalMouseWorld().X, .13f);
            for (int i = -2; i <= 1; i++)
            {
                float beginYPos = position.Y + i * 100f;
                Vector2 beginPos = new Vector2(beginXPos, beginYPos);
                velocity = beginPos.GetNormalVector2(player.LocalMouseWorld());
                Projectile.NewProjectileDirect(source, beginPos, velocity.ToSafeNormalize() * 10f, ProjectileType<HypnagogiaStar>(), damage / 2, knockback, player.whoAmI);
            }
            return false;
        }
    }
}
