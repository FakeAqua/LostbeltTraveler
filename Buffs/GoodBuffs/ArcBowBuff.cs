using LostbeltTraveler.Globals.Database.IDSets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.GoodBuffs
{
    public class ArcBowBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            ScarletBuffIDSets.IsStatueBuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            int defense = player.Lostbelt().arcBowAdding / 10;
            int level = player.Lostbelt().arcBowLevel;
            if (player.HasBuff(BuffID.ManaSickness))
            {
                float ratios = level == 1 ? .25f : level == 2 ? .5f : .75f;
                defense = (int)(defense * ratios);
            }
            player.statDefense += defense;

        }
    }
}
