using ContinentOfJourney.Items;
using LostbeltTraveler.Globals.Configs;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Materials;
using LostbeltTraveler.Projs.Melee;
using LostbeltTraveler.Rarity.RarityShiny;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class EclipseWraith : ThrownSpearClass
    {
        public override bool NotHomewardJourneySpear => true;
        public override bool HasLegendary => true;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.ScarletRed);
        }
        public override void ExSD()
        {
            Item.width = Item.height = 50;
            Item.damage = 75;
            Item.useTime = Item.useAnimation = 26;
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileType<EclipseWraithProj>();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = LostbeltSoundAssets.SodomsDisaster_Toss with { MaxInstances = 0, Pitch = 0.21f, Volume = 0.74f };
            Item.Lostbelt().EnableCritDamage = true;
            Item.Lostbelt().CritsDamageBonus = 0.30f;
            Item.Lostbelt().drawFlavorTooltip = true;
        }
        public override void ModifyWeaponCrit(Player player, ref float crit) => crit += 26f;
        public override Color MainTooltipColor => Color.Lerp(Color.Red, Color.Crimson, 0.65f)
;
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<FierySpear>().
                AddIngredient<LightBiteThrown>().
                AddIngredient<DisasterBar>(10).
                AddTile(TileID.MythrilAnvil).
                Register();
            CreateRecipe().
                AddIngredient<FierySpear>().
                AddIngredient<LightBite>().
                AddIngredient<DisasterBar>(10).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();

        }
    }
}
