using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Magic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class AbyssalWorld :LostbeltWeaponoutItemClass
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public LocalizedText PanelTooltip { get; private set; }
        public override void ExSSD()
        {
            
            PanelTooltip = this.GetLocalization("PanelTooltip");
        }
        public override void ExSD()
        {
            Item.width = Item.height = 72;
            Item.Lostbelt().NotFinished = true;
            Item.damage = 108;
            Item.useTime = Item.useAnimation = 35;
            Item.rare = ItemRarityID.Yellow;
            Item.shootSpeed = 18f;
            Item.knockBack = 2;
            Item.shoot = ProjectileType<AbyssalWorldHeldProj>();
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override bool CanShoot(Player player) => !player.HasProj<AbyssalWorldHeldProj>();
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.UnholyTrident).
                AddIngredient<DeepBar>(15).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
