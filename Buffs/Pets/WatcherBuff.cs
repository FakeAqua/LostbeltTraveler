using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Buffs.Pets
{
    public class WatcherBuff : PetsBuff
    {
        public override int PetProjType => ProjectileType<WatcherProj>();

    }
}
