using ContinentOfJourney.Items.Material;
using ContinentOfJourney.Tiles;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.FloretProtectorExecutor
{
    [AutoloadEquip(EquipType.Body)]
    public class FloretProtectorExecutorBody : LostbeltArmor
    {
        public float Damage = .1f;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Life);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent());
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(150, 1);
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.Lostbelt().drawBuffIcon = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += Damage;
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
