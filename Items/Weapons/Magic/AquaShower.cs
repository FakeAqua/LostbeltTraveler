using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Projs.Magic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class AquaShower:LostbeltWeaponoutItemClass
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSSD()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.damage = 95;
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.knockBack = 2;
            Item.SetUpNoUseGraphicItem(true);
            Item.useTime = Item.useAnimation = 24;
            Item.crit = 5;
            Item.mana = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ProjectileType<AquaShowerHeldProj>();
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.GoldenShower).
                AddIngredient<CubistBar>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
