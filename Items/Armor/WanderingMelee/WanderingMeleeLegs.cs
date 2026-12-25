using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.WanderingMelee
{
    [AutoloadEquip(EquipType.Legs)]
    public class WanderingMeleeLegs : LostbeltArmor
    {
        public float Speed = .2f;

        public override void SetStaticDefaults()
        {
            //EquipLoader.AddEquipTexture(Mod, Texture + "_LegsExtension", EquipType.Shoes, null, Name + "Extension");
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Speed.ToPercent());
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += Speed;
            player.GetAttackSpeed<MeleeDamageClass>() += Speed;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            WanderingMeleeHead.ExModify(Item, tooltips);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.ClayBlock, 10).
                AddIngredient(ItemID.Firefly, 3).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.RoninPants).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();

        }
    }
}
