using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class CastoriaBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<CastoriaProj>();
    }
}
