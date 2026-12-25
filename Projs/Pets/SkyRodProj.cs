using LostbeltTraveler.Globals.Classes;

namespace LostbeltTraveler.Projs.Pets
{
    public class SkyRodProj : LostbeltPetProjs
    {
        public override void SetStaticDefaults()
        {
            LostbeltMethods.PetStaticDefaultsCommon(Type, 4);
        }
        public override void SimplePetFunction()
        {
        }
        public override void PetAI()
        {
            base.PetAI();
        }
        public void IdlePosUpdate()
        {
            Vector2 targetpos = Owner.MountedCenter + Vector2.UnitX * 100 * Owner.direction - Vector2.UnitY * 100;
            Projectile.direction = Projectile.spriteDirection = Owner.direction;
            //Vector2 targetvel
        }
    }
}
