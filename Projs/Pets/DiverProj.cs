using LostbeltTraveler.Buffs.Pets;
using LostbeltTraveler.Globals.Classes;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Pets
{
    public class DiverProj : LostbeltPetProjs
    {
        public override int LinkedBuff => BuffType<DiverBuff>();
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Type], 18)
                .WithOffset(-10, -20f)
                .WithSpriteDirection(-1)
                .WithCode(DelegateMethods.CharacterPreview.Float);
        }
        public override void ExSD()
        {
            Projectile.CloneDefaults(ProjectileID.ZephyrFish);
            AIType = ProjectileID.ZephyrFish;
        }
    }
}
