using ContinentOfJourney.Items.Material;
using ContinentOfJourney.Tiles;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.FloretProtectorExecutor
{
    public class FloretData
    {
        public static int DaybloomLifeRegen = 8;
        public static int DaybloomDefense = 30;
        public static int DaybloomExDefense = 10;
        public static int DaybloomExLifeRegen = 4;
        public static float MoonglowDR = .12f;
        public static float MoonglowBackDR = .65f;
        public static float MoonglowExDR = .08f;
        public static float MoonglowExBackDR = .25f;
        public static float DeathWeedDamage = .2f;
        public static int DeathWeedCrit = 20;
        public static float DeathWeedExDamage = .1f;
        public static int DeathWeedExCrit = 10;
        public static int FireblossomRegenFrame = 4;
        public static int FireblossomRegenExFrame = 8;
        public static float WaterleafManaAbsorbDR = .5f;
        public static float BlinkrootMiningSpeed = .5f;
        public static float BlinkrootExMiningSpeed = .3f;
        public static int ShiverthornChance = 4;
        public static float ShiverthornDamage = .15f;
        public static float ShiverthornExDamage = .1f;
    }

    [AutoloadEquip(EquipType.Head)]
    public class FloretProtectorExecutorHead : LostbeltArmor
    {
        public float Damage = .2f;
        public int Crit = 20;
        public float SetDamage = .1f;
        public int SetCrit = 10;
        public float SetCritDamage = .2f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), Crit + "%");
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Life);
            this.GetLocalization("SetBonus");
            this.GetLocalization("BuffDetail");
        }
        public override void ExSD()
        {
            Item.defense = Item.FastSetArmorDefense(150);
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.Lostbelt().drawBuffIcon = true;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += Crit;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<FloretProtectorExecutorBody>() && legs.type == ItemType<FloretProtectorExecutorLegs>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.Lostbelt().floretProtectorExecutor = true;
            player.GetDamage<ExecutorDamageClass>() += SetDamage;
            player.GetCritChance<ExecutorDamageClass>() += SetCrit;
            player.Lostbelt().critDamageExecutor += SetCritDamage;
            string setBonusText = this.GetLocalization("SetBonus")
                .WithFormatArgs(SetDamage.ToPercent(), SetCrit + "%", SetCritDamage.ToPercent()).Value;
            if (Main.keyState.PressingAlt())
            {
                setBonusText = this.GetLocalization("BuffDetail").WithFormatArgs(
                    //太阳花
                    GetHerbName(ItemID.Daybloom), "+" + FloretData.DaybloomDefense, FloretData.DaybloomLifeRegen.ToLifeRegenFormat(), "+" + FloretData.DaybloomExDefense, FloretData.DaybloomExLifeRegen.ToLifeRegenFormat(),
                    //月光花
                    GetHerbName(ItemID.Moonglow), FloretData.MoonglowDR.ToPercent(), FloretData.MoonglowBackDR.ToPercent(), FloretData.MoonglowExDR.ToPercent(), FloretData.MoonglowExBackDR.ToPercent(),
                    //死亡草
                    GetHerbName(ItemID.Deathweed), FloretData.DeathWeedDamage.ToPercent(), FloretData.DeathWeedCrit + "%", FloretData.DeathWeedExDamage.ToPercent(), FloretData.DeathWeedExCrit + "%",
                    //火焰花
                    GetHerbName(ItemID.Fireblossom), FloretData.FireblossomRegenFrame, FloretData.FireblossomRegenExFrame,
                    //水叶草
                    GetHerbName(ItemID.Waterleaf), FloretData.WaterleafManaAbsorbDR.ToPercent(),
                    //闪耀根
                    GetHerbName(ItemID.Blinkroot), FloretData.BlinkrootMiningSpeed.ToPercent(), FloretData.BlinkrootExMiningSpeed.ToPercent(),
                    //寒蝉棘
                    GetHerbName(ItemID.Shiverthorn), FloretData.ShiverthornChance, (1 + FloretData.ShiverthornDamage).ToString() + "x", (1 + FloretData.ShiverthornExDamage).ToString() + "x").Value;
            }
            player.setBonus += "\n" + setBonusText;
        }
        private string GetHerbName(short herbType)
        {
            return "[i:" + ItemID.Search.GetName(herbType) + "]";
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Glass, 20).
                AddIngredient(ItemID.DirtBlock, 10).
                AddIngredient(ItemID.Daybloom).
                AddIngredient<EssenceofLife>(10).
                AddTile<FountainofLife>().
                Register();
        }

    }
}
