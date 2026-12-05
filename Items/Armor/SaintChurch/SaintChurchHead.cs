using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.SaintChurch
{
    [AutoloadEquip(EquipType.Head)]
    public class SaintChurchHead : LostbeltArmor
    {
        public float Damage = .08f;
        public int Crit = 10;
        public float CritDamage = .15f;

        public static float RespawnLifePercentFirst = .20f;
        public static float RespawnLifePercent = .10f;
        public static float DamageBonus = .05f;
        public static int CritBonus = 5;
        public static int Aggro = 1000;
        public static int RespawnChance = 1;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateGolden);
            ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%", CritDamage.ToPercent());
        public override void ExSD()
        {
            Item.defense = 12;
            Item.SetUpRarityPrice(ItemRarityID.Yellow);
            Item.Lostbelt().drawBuffIconAndDetail = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crit;
            player.Lostbelt().critDamageExecutor += CritDamage;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<SaintChurchBody>() && legs.type == ItemType<SaintChurchLegs>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += '\n' + this.GetLocalization("SetBonus").WithFormatArgs(Aggro, RespawnLifePercentFirst.ToPercent(), RespawnLifePercent.ToPercent(), DamageBonus.ToPercent(), CritBonus + "%").Value;
            player.Lostbelt().saintChurch = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<DeepBar>(6).
                AddIngredient(ItemID.Silk, 6).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
