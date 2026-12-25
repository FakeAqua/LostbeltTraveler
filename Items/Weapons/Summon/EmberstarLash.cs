using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Materials;
using LostbeltTraveler.Projs.Summon;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Summon
{
    public class EmberstarLash : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Summon;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Solar);
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Item.DefaultToWhip(ProjectileType<EmberstarLashProj>(), 210, 4f, 16f);
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
        }
        public override bool MeleePrefix()
        {
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.FireWhip).
                AddIngredient<DisasterBar>(10).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
