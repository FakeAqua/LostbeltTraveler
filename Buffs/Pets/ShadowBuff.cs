using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class ShadowBuff : PetsBuff
    {
        public override bool IsLightPet => true;
        public override int PetProjType => ProjectileType<ShadowProj>();

    }
}
