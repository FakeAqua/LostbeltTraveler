using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace LostbeltTraveler.Items.Armor.WanderingMelee
{
    [AutoloadEquip(EquipType.Head)]
    public class WanderingMeleeHead : LostbeltArmor
    {
        public int CritChacne = 24;
        public int LifeRegen = 10;
        public float DR = .1f;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
            this.GetLocalization("SetBonus");
            this.GetLocalization("FlavorTooltips");
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(CritChacne + "%");
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<MeleeDamageClass>() += CritChacne;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.Lostbelt().lifeRegenPool += LifeRegen;
            player.endurance += DR;
            player.setBonus += "\n" + this.GetLocalization("SetBonus").WithFormatArgs(LifeRegen.ToLifeRegenFormat(), DR.ToPercent());
            player.Lostbelt().wanderingMelee = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            ExModify(Item, tooltips);
        }
        public static void ExModify(Item item, List<TooltipLine> tooltips)
        {
            Mod Mod = LostbeltTraveler.Instance;
            if (item.ModItem is not null && item.ModItem.Mod == Mod)
            {
                string path = GetInstance<WanderingMeleeHead>().GetLocalizationKey("FlavorTooltips");
                int index = tooltips.FindLineIndexLast("Tooltip") + 1;
                LocalizedText register = Language.GetOrRegister(path);
                string[] v = register.Value.Split('\n');
                if (v.Length == 1)
                {
                    tooltips.CreateTooltipDirect(">" + register.Value, Color.LightSkyBlue, Mod, "FlavorTooltipsName", index);
                }
                else
                {
                    for (int i = v.Length - 1; i >= 0; i--)
                    {
                        tooltips.Insert(index, new TooltipLine(Mod, "FlavorTooltipsName" + i, "|" + v[i]) { OverrideColor = Color.LightSkyBlue });
                    }
                }
            }
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<WanderingMeleeBody>() && legs.type == ItemType<WanderingMeleeLegs>();
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Silk, 20).
                AddIngredient(ItemID.Firefly, 3).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                AddTile(TileID.MythrilAnvil).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.RoninHat).
                AddIngredient<DeepBar>(10).
                AddIngredient<AbyssalChunk>(5).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();

        }
    }
}
