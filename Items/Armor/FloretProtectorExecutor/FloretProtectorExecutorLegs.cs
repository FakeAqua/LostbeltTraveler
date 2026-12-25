using ContinentOfJourney.Items.Material;
using ContinentOfJourney.Tiles;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.FloretProtectorExecutor
{
    [AutoloadEquip(EquipType.Legs)]
    public class FloretProtectorExecutorLegs : LostbeltArmor
    {
        public float Damage = .05f;
        public int Crit = 5;
        public float MoveSpeed = .2f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%", MoveSpeed.ToPercent());
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Life);
        }
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(150, 2);
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.Lostbelt().drawBuffIcon = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += Damage;
            player.GetCritChance<GenericDamageClass>() += Crit;
            player.moveSpeed += MoveSpeed;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 20).
                AddIngredient(ItemID.DirtBlock, 15).
                AddIngredient<EssenceofLife>(10).
                AddTile<FountainofLife>().
                Register();
        }

    }
}
