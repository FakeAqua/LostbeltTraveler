using ContinentOfJourney.Items;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Projs.Melee;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class PrismBlade : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public static float HighDamageLifeRatios = .8f;
        public static float HealLifeRatios = .1f;
        public static float HighDamageMult = 2f;
        public static float HealMult = .05f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(HighDamageLifeRatios.ToPercent(), HealLifeRatios.ToPercent(), HighDamageMult.ToPercent(), HealMult.ToPercent());
        public override void SetStaticDefaults()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override bool MeleePrefix()
        {
            return true;
        }
        public override void ExSD()
        {
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.damage = 423;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 31;
            Item.knockBack = 4;
            Item.shootSpeed = 16;
            Item.shoot = ProjectileType<PrismBladeHeldProj>();
        }
        public override bool CanShoot(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 dir = (player.LocalMouseWorld() - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            ((PrismBladeHeldProj)proj.ModProjectile).TargetRotation = dir.ToRotation();
            ((PrismBladeHeldProj)proj.ModProjectile).Flip = Main.rand.NextBool();
            return false;
        }
        public override void HoldItem(Player player)
        {
            base.HoldItem(player);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<StardustGreatsword>().
                AddIngredient<DestroyerBlade>().
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
