using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace LostbeltTraveler.Buffs.Whips
{
    public class RockSpineWhipBuff:WhipBuff
    {
        public static int WhipTagDamage = 5;
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.Lostbelt().summonFlatDamage += WhipTagDamage;
            base.Update(npc, ref buffIndex);
        }
    }
}
