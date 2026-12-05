using LostbeltTraveler.Projs.Pets;
using Terraria;

namespace LostbeltTraveler.Buffs.Pets
{
    public class SonBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<SonProj>();
    }
}
