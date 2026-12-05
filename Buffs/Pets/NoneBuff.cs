using LostbeltTraveler.Projs.Pets;
using Terraria;

namespace LostbeltTraveler.Buffs.Pets
{
    public class NoneBuff : PetsBuff
    {
        public override bool IsLightPet => true;
        public override int PetProjType => ProjectileType<NoneProj>();
    }
}
