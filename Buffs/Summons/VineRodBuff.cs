using LostbeltTraveler.Projs.Summon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.Summons
{
    public abstract class SummonBuff :ModBuff
    {
        protected abstract int ProjType { get; }
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override bool RightClick(int buffIndex)
        {
            foreach(var p in Main.ActiveProjectiles)
            {
                if(p.type == ProjType&&p.owner == Main.myPlayer)
                {
                    p.Kill();
                    Main.player[p.owner].ClearBuff(buffIndex);
                }
            }
            return true;
        }
    }
    public class VineRodBuff:SummonBuff
    {
        protected override int ProjType => ProjectileType<VineRodMinion>();
    }
}
