using LostbeltTraveler.Buffs.Pets;
using LostbeltTraveler.Projs.Pets;

namespace LostbeltTraveler.Items.Pets
{
    public class MaterItem : LostbeltPetItem
    {
        public override int PetProjType => ProjectileType<MaterProj>();
        public override int PetBuffType => BuffType<MaterBuff>();

    }
}
