using LostbeltTraveler.Cooldowns;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Projs.Melee;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class StardustGreatsword : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public bool Reverse = false;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.StardustFancy);
        }
        public override void ExSD()
        {
            Item.damage = 120;
            Item.knockBack = 2;
            Item.useTime = Item.useAnimation = 30;
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.SetUpNoUseGraphicItem(true);
            Item.shootSpeed = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shoot = ProjectileType<StardustHeavySwordHeldProj>();
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            Item.FastSetUp(lines, x, y, GetInstance<StardustBlessingCooldown>(),
                Color.White, Color.Lerp(Color.RoyalBlue, Color.DarkBlue, .5f), Color.DodgerBlue, Color.White, drawShinyTextbox: true);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override bool CanShoot(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 dir = (player.LocalMouseWorld() - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            ((StardustHeavySwordHeldProj)proj.ModProjectile).TargetRotation = dir.ToRotation();
            ((StardustHeavySwordHeldProj)proj.ModProjectile).Flip = Reverse;
            Reverse = !Reverse;

            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<Tepeyollotl>().
                AddIngredient(ItemID.FragmentStardust, 12).
                AddTile(TileID.LunarCraftingStation).
                Register();
        }
    }
}
