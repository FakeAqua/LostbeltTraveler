using LostbeltTraveler.Buffs.Pets;

namespace LostbeltTraveler.Projs.Pets
{
    public class LouhiProj : DracoProj
    {
        public override int TotalFrames => 6;
        public override int LinkedBuff => BuffType<LouhiBuff>();

    }
}
