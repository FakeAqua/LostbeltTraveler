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
    public class LeafStorm:LostbeltWeaponoutItemClass
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSSD()
        {
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.damage = 100;
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.knockBack = 2;
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.SetUpNoUseGraphicItem(true);
            Item.ArmorPenetration = 32; 
            Item.useTime = Item.useAnimation = 32;
            Item.crit = 22;
            Item.mana = 11;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ProjectileType<LeafStormHeldProj>();

        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.CrystalStorm).
                AddIngredient<LivingBar>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
