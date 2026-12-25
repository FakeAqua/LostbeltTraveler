using ContinentOfJourney.Items;
using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Projs.Executor.ColdSteel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Executor.ColdSteel
{
    public class StormSaber : ExecutorWeaponClass
    {
        public override ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.ColdSteel;
        public override int ExecutionProgress => 10;
        public override void ExSSD()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.damage = 360;
            Item.useTime = Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileType<StormSaberHeldProj>();
            Item.knockBack = 4f;
            Item.SetUpRarityPrice(ItemRarityID.Green);
            Item.SetUpNoUseGraphicItem(true);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool exe = player.GetExecutionSrike();
            Vector2 dir = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            proj.Lostbelt().HasExecutionMechanic = true;
            proj.Lostbelt().ExecutionStrike = exe;
            ((StormSaberHeldProj)proj.ModProjectile).BeginTargetRotation = dir.ToRotation();
            ((StormSaberHeldProj)proj.ModProjectile).Flip = Main.rand.NextBool();
            return false;
        }
        public override void HoldItem(Player player)
        {
            player.AddBuff(BuffType<GiantKillerBuff>(), 2);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<TornadoScythe>().
                AddIngredient<SoulofBlight>(5).
                AddIngredient<DeepBar>(5).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
