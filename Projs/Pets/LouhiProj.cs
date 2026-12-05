using LostbeltTraveler.Buffs.Pets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LostbeltTraveler.Projs.Pets
{
    public class LouhiProj: DracoProj
    {
        public override int TotalFrames => 6;
        public override int LinkedBuff => BuffType<LouhiBuff>();
       
    }
}
