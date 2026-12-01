using LostbeltTraveler.Items.Accessories;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.Status
{
    public class HeartoftheCrystalBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        public override LocalizedText Description => base.Description;
        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            int manaReduce = Main.LocalPlayer.Lostbelt().heartoftheCrystalManaCounts * HeartoftheCrystal.ReduceMana;
            tip = tip.Replace('0', (char)manaReduce);
            //base.ModifyBuffText(ref buffName, ref tip, ref rare);
        }
        public override void Update(Player player, ref int buffIndex)
        {
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
        }
    }
}
