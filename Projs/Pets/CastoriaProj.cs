using LostbeltTraveler.Buffs.Pets;

namespace LostbeltTraveler.Projs.Pets
{
    public class CastoriaProj : DracoProj
    {
        public override int TotalFrames => 6;
        public override int LinkedBuff => BuffType<CastoriaBuff>();
    }
}
