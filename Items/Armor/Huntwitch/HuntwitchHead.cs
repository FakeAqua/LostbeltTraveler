using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Armor.Gunwitch;
using LostbeltTraveler.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.Huntwitch
{
    [AutoloadEquip(EquipType.Head)]
    public class HuntwitchHead : LostbeltItemClassAlt
    {
        public override string Matcher => AssetsMatcher.Items.Armors;
        public float Damage = .10f;
        public float CritDamage = .16f;
        public int Slot = 1;
        public int NormalSlot = 1;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            this.GetLocalization("SetBonus");
            LostbeltList.ShinyRarityItemDictionary.Add(Type, Globals.Database.Enums.ShinyRarityType.Gunwitch);
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Damage.ToPercent(), NormalSlot);
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.defense = Item.FastSetArmorDefense(46);
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.maxTurrets += NormalSlot;
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus += '\n' + this.GetLocalization("SetBonus").WithFormatArgs(CritDamage.ToPercent(), Slot).Value;
            player.Lostbelt().critDamageExecutor += CritDamage;
            player.Lostbelt().huntwitch = true;
            player.maxTurrets += Slot;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == Type && body.type == ItemType<HuntwitchBody>() && legs.type == ItemType<HuntwitchLegs>();
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<GunwitchHead>().
                AddIngredient<DisasterEssence>(10).
                AddIngredient(ItemID.DefenderMedal, 50).
                AddTile(TileID.WorkBenches).
                DisableDecraft().
                Register();

        }
    }
}
