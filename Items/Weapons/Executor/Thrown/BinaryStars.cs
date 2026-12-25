using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Globals.Players.InnerCooldown.Methods;
using LostbeltTraveler.Projs.Executor.Thrown;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Executor.Thrown
{
    public class BinaryStars : ExecutorWeaponClass
    {
        public override float ExecutionStrikeDamageMult => 1.0f;
        public override int ExecutionProgress => 36;
        public override ExecutorWeaponType ExecutorWeaponType => ExecutorWeaponType.Throw;
        public override void ExSSD()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Nebula);
            ScarletItemIDSets.GrantsBoosterAfterSon[Type] = true;
        }
        protected override ColorStructe ShinyColorStruct => new(true, Color.Lerp(Color.Purple, Color.Black, .575f), Color.Lerp(Color.MediumPurple, Color.HotPink, 0.2f), Color.Lerp(Color.Purple, Color.White, .5f));
        protected override SideTextColorData ShinyColorData => SideTextPresets.NebulaSideText;
        public override void ExSD()
        {
            Item.DamageType = ExecutorDamageClass.Instance;
            Item.damage = 290;
            Item.useTime = Item.useAnimation = 10;
            Item.shootSpeed = 20f;
            Item.SetUpRarityPrice(ItemRarityID.Red);
            Item.SetUpNoUseGraphicItem();
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ProjectileType<BinaryStarsProj>();
            Item.knockBack = 12f;
        }
        public override void HoldItem(Player player)
        {
            if (player.itemTime > 0)
            {
                if (player.miscCounter % 20 == 0)
                {
                    player.AddExecutionTimeDirectly(Type);
                }
                player.AddInnerCooldown(InnerCooldownType.BinaryStarCharing, 60);
            }
            else
            {
                if (!player.HasInnerCooldown(InnerCooldownType.BinaryStarCharing))
                {
                    if (player.miscCounter % 10 == 0)
                    {
                        player.AddExecutionTimeDirectly(Type);
                    }
                }
            }
            base.HoldItem(player);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<AetherfireSmasher>().
                AddIngredient<LunarHammer>().
                AddIngredient<SunlightGel>(10).
                AddTile<ContinentOfJourney.Tiles.FinalAnvil>().
                Register();

        }
    }
}