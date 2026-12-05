using LostbeltTraveler.Buffs.Pets;
using LostbeltTraveler.Globals.Classes;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Pets
{
    public class WhaleProj : LostbeltPetProjs
    {
        public override int TotalFrames => 4;
        public override int LinkedBuff => BuffType<WhaleBuff>();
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
        public override bool PreAI()
        {
            return true;
        }
    }
}
