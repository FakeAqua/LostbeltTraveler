using LostbeltTraveler.Items.Weapons.Melee;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.GoodBuffs
{
    public class EnchantOrderBuff:ModBuff
    {
        public override void SetStaticDefaults()
        {
                        Main.buffNoSave[Type] = false;
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            base.Update(npc, ref buffIndex);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.pickSpeed -= EnchantedSwordfish.MiningSpeed;
            player.statDefense += EnchantedSwordfish.Defense;
            base.Update(player, ref buffIndex);
        }
    }
}
