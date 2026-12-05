using LostbeltTraveler.Projs.Pets;
using Terraria;

namespace LostbeltTraveler.Buffs.Pets
{
    public class DracoBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<DracoProj>();
    }
}
