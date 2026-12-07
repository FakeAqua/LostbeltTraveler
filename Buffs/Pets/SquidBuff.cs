using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class SquidBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<SquidProj>();
    }
}
