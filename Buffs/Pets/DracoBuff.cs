using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class DracoBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<DracoProj>();
    }
}
