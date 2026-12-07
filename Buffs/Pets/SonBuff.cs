using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class SonBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<SonProj>();
    }
}
