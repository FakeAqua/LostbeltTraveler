using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Cooldowns;
using LostbeltTraveler.Core;
using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Projs.Melee;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class Tepeyollotl : LostbeltWeapon
    {
        public bool Flip = false;
        public override void SetStaticDefaults()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.damage = 120;
            Item.knockBack = 2;
            Item.useTime = Item.useAnimation = 30;
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.SetUpNoUseGraphicItem(true);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.shoot = ProjectileType<TepeyollotlHeldProj>();
            Item.shootSpeed = 16;
            Item.useStyle = ItemUseStyleID.Swing;
        }
        public override bool CanShoot(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            Item.FastSetUp(lines, x, y, GetInstance<BattleContinueCooldown>(), Color.White, Color.DarkOrange, Color.OrangeRed, Color.LightGoldenrodYellow, default, true);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale = player.GetAdjustedItemScale(Item); // Get the melee scale of the player and item.
            Vector2 dir = (player.LocalMouseWorld() - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI, Flip.ToDirectionInt() * player.direction, player.itemAnimationMax, adjustedItemScale);
            ((TepeyollotlHeldProj)proj.ModProjectile).TargetRotation = dir.ToRotation();
            ((TepeyollotlHeldProj)proj.ModProjectile).Flip = Flip;
            Flip = !Flip;
            return false;
        }
        public override void HoldItem(Player player)
        {
            player.AddBuff(BuffType<GiantKillerBuff>(), 2);
            player.AddBuff(BuffType<DivineKillerBuff>(), 2);
            player.AddBuff(BuffType<DaylightDisabledBuff>(), 2);
            player.AddCooldown(ScarletContent.CooldownType<BattleContinueCooldown>(), 8);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<MeteoriteHeavySword>().
                AddIngredient(ItemID.SoulofSight, 5).
                AddIngredient(ItemID.SoulofMight, 5).
                AddIngredient(ItemID.SoulofFright, 5).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
