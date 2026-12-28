using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.Interfaces;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Materials;
using LostbeltTraveler.Projs.Melee;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class ReceptiveVirtue:LostbeltWeapon,IOverrideInventoryDraw
    {
                public bool Flip = false;
        public override void SetStaticDefaults()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
            ScarletItemIDSets.GrantsBoosterAfterSon[Type] = true;
            ScarletItemIDSets.NeedsToUseProjectileTextureInInsepction[Type] = ProjectileType<ReceptiveVirtueHeldProj>();
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
        }
        public override void ExSD()
        {
            Item.damage = 4302;
            Item.knockBack = 2;
            Item.useTime = Item.useAnimation = 32;
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.SetUpNoUseGraphicItem(true);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.shoot = ProjectileType<ReceptiveVirtueHeldProj>();
            Item.shootSpeed = 16;
            Item.useStyle = ItemUseStyleID.Swing;
        }
        public override bool CanShoot(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale = player.GetAdjustedItemScale(Item); // Get the melee scale of the player and item.
            Vector2 dir = (player.LocalMouseWorld() - player.Center).SafeNormalize(Vector2.UnitX);
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI, Flip.ToDirectionInt() * player.direction, player.itemAnimationMax, adjustedItemScale);
            ((ReceptiveVirtueHeldProj)proj.ModProjectile).TargetRotation = dir.ToRotation();
            ((ReceptiveVirtueHeldProj)proj.ModProjectile).Flip = Flip;
            Flip = !Flip;
            return false;
        }
        public override void HoldItem(Player player)
        {
            player.AddBuff(BuffType<DivineKillerBuff>(), 2);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<PrismBlade>().
                AddIngredient<CrownofSilveryLight>(15).
                AddIngredient(FinalAnvilTile).
                Register();
        }
    }
}
