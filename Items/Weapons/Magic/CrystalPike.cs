using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Magic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class CrystalPike : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSD()
        {
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.damage = 35;
            Item.useTime = Item.useAnimation = 35;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.mana = 20;
            Item.shootSpeed = 16;
            Item.shoot = ProjectileType<CrystalPikeProj>();
            Item.knockBack = 4;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ScarletSound(SoundID.Item102, position, .9f, 0, .3f);
            Projectile proj2 = Projectile.NewProjectileDirect(source, position, velocity, ProjectileType<LostbeltStaffProj>(), 0, 0, player.whoAmI);
            if (proj2.ModProjectile is LostbeltStaffProj holdout)
            {
                holdout.SetUpHoldoutData(Type, 1f, Item.useAnimation, new Vector2(20, -20));
            }
            for (int i = 0; i < (7); i++)
            {
                Vector2 randomVelocity = velocity.ToSafeNormalize().RotatedByRandom(ToRadians(12.5f)) * Main.rand.NextFloat(0.88f, 1.12f);
                Projectile proj = Projectile.NewProjectileDirect(source, position, randomVelocity * Item.shootSpeed, type, damage, knockback, player.whoAmI);
            }
            Vector2 pos = position + velocity.ToSafeNormalize() * 60f;
            for (int i = 0; i < 5; i++)
            {
                ECSParticle.ShinyCrossStarECS(pos, RandVelTwoPi(0.3f, 1.4f) * 2, Color.RoyalBlue, 30, 1, .2f);
            }
            for (int i = 0; i < 5; i++)
            {
                ECSParticle.StarShape(pos, RandVelTwoPi(0.3f, 1.4f) * 2, Color.RoyalBlue, 30, 1, .5f, blendstate: BlendState.Additive);
            }

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.SapphireStaff).
                AddIngredient<SwollenStar>(15).
                AddTile(TileID.Anvils).
                Register();
        }
    }
}
