using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class NoneBuff : PetsBuff
    {
        public override bool IsLightPet => true;
        public override int PetProjType => ProjectileType<NoneProj>();
    }
}
