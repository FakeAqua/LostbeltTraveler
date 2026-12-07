using ContinentOfJourney.Items.Vanity;
using ContinentOfJourney.Tiles;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Projs.Magic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class BookofMatters : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;

        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Matter);
        }
        public override void ExSD()
        {
            Item.damage = 2037;
            Item.knockBack = 10;
            Item.shootSpeed = 16f;
            Item.crit = 36;
            Item.useTime = Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.noMelee = true;
            Item.channel = true;
            Item.shoot = ProjectileType<BookofMattersProj>();

        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ScarletSound(LostbeltSoundAssets.Blunt_Swing, position, .8f, 1, .3f, 0, 1);
            //Projectile proj2 = Projectile.NewProjectileDirect(source, position, velocity, ProjectileType<LostbeltStaffProj>(), 0, 0, player.whoAmI);
            //if (proj2.ModProjectile is LostbeltStaffProj holdout)
            //{
            //    holdout.SetUpHoldoutData(Type, 0, Item.useAnimation, new Vector2(0, 0));
            //}
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<TheMaterealizerMask>().
                AddIngredient(ItemID.BookofSkulls).
                AddTile<FountainofMatter>().
                Register();
        }
    }
}
