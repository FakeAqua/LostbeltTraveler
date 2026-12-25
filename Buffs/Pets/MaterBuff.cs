using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class MaterBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<MaterProj>();
    }
}
