using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Vanity.Arceca;
using LostbeltTraveler.Items.Vanity.Misc;
using LostbeltTraveler.Items.Vanity.Yards;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace LostbeltTraveler.Globals.Players.VanitySets
{
    public class MenuVanityPlayer : ModPlayer
    {
        public virtual int VanityItemType => -1;
        public bool Equipped = false;
        public override void ResetEffects()
        {
            Equipped = false;
        }
        public override void SaveData(TagCompound tag)
        {
            tag.Add(nameof(Equipped), Equipped);
        }
        public override void LoadData(TagCompound tag)
        {
            Equipped = tag.GetBool(nameof(Equipped));
        }
        public override void FrameEffects()
        {
            bool equip = false;
            if (Main.gameMenu)
            {
                GetArmorSlotItem(ref equip, out int type);
                if (equip && type != -1)
                {
                    string name = LostbeltList.VanityItemDictionary[type];
                    //怎么都是特殊情况。
                    if (ScarletVanityPlayer.HasBackHair.Contains(name))
                        Player.back = EquipLoader.GetEquipSlot(Mod, name, EquipType.Back);
                    Player.legs = EquipLoader.GetEquipSlot(Mod, name, EquipType.Legs);
                    Player.body = EquipLoader.GetEquipSlot(Mod, name, EquipType.Body);
                    Player.head = EquipLoader.GetEquipSlot(Mod, name, EquipType.Head);
                    ExArmor();
                }
            }
        }
        public virtual void ExArmor()
        {

        }
        public void GetArmorSlotItem(ref bool equip, out int type)
        {
            type = -1;
            foreach (Item item in Player.armor)
            {
                if (LostbeltList.VanityItemDictionary.ContainsKey(item.type))
                {
                    equip = true;
                    type = item.type;
                }
            }
        }
    }
    public class LacrimosaPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<LacrimosaItem>();
    }
    public class TairitsuPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<TairitsuItem>();
    }
    public class HikariPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<HikariItem>();
    }
    public class CantonesePlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<CantoneseGirlItem>();
    }
    public class LeafMaidPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<LeafMaidItem>();
    }
    public class RedDragonPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<RedDragonItem>();
    }
    public class KajuPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<KajuItem>();
    }
    public class KeiPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<TendouKeiItem>();
    }
    public class MollyPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<MollyItem>();
    }
    public class ArisuPlayer : MenuVanityPlayer
    {
        public override int VanityItemType => ItemType<TendouArisuItem>();
    }
}
