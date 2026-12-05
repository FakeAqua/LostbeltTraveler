using LostbeltTraveler.Projs.Pets;
using Terraria;

namespace LostbeltTraveler.Buffs.Pets
{
    public class SquidBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<SquidProj>();
    }
}
