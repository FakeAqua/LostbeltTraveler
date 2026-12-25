using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Items.Materials;
using LostbeltTraveler.Projs.Executor.Thrown;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Executor.Thrown
{
    public class EndlessWar : ExecutorWeaponClass
    {
        public override float ExecutionStrikeDamageMult => 1.0f;
        public override int ExecutionProgress => 50;
        public override ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.Throw;
        protected override SideTextColorData ShinyColorData => SideTextPresets.StardustSideText;
        public override void ExSSD()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.StardustFancy);
            ScarletItemIDSets.ForceToTacticalExecute[Type] = true;
            ScarletItemIDSets.GrantsBoosterAfterSon[Type] = true;
        }
        public override void ExSD()
        {
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpDamageItem(1556, 2);
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.Lostbelt().drawFlavorTooltip = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shoot = ProjectileType<EndlessWarProj>();
            Item.shootSpeed = 21;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ScarletSound(SoundID.DD2_MonkStaffSwing, position);
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
        public override void HoldItem(Player player)
        {
            player.noKnockback = true;
            player.AddBuff(BuffType<DivineKillerBuff>(), 2);
            if (player.HasProj<EndlessWarMinion>() || player.HasProj<EndlessWarSmasher>() || player.HasProj<EndlessWarHeavySmasher>())
                return;
            int projDamage = (int)player.GetTotalDamage(Item.DamageType).ApplyTo(Item.damage);
            Projectile proj = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ProjectileType<EndlessWarMinion>(), projDamage, Item.knockBack, player.whoAmI);
            proj.originalDamage = projDamage;
            proj.netUpdate = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<BinaryStars>().
                AddIngredient<DeathTolls>().
                AddIngredient<GaiaStriker>().
                AddIngredient<CrownofSilveryLight>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
