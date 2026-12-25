using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Classes
{
    public abstract class LostbeltPetProjs : ModProjectile, ILocalizedModType
    {
        public new string LocalizationCategory => "Projs.Friendly.Pets";
        public static string TexturePath = "LostbeltTraveler/Assets/Texture/Pets/Pet_";
        public override string Texture => TexturePath + GetType().Name;
        public Player Owner => Main.player[Projectile.owner];
        public virtual int TotalFrames => 0;
        public virtual float FrameSpeed => 10f;
        public virtual int ExtraUpdates => 0;
        public virtual int LinkedBuff => -1;
        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
        }
        public override void SetDefaults()
        {
            LostbeltMethods.PetDefaultsCommon(Projectile, 20, 20);
            ExSD();
        }
        public virtual void ExSD()
        {
        }
        public override void AI()
        {
            if (LostbeltMethods.PetCommonBuffCheck(Projectile, LinkedBuff))
                Projectile.Kill();

            SimplePetFunction();
            //SimplePetAnimation(FrameSpeed);
            PetAI();
        }
        /// <summary>
        /// 这里才是实际写宠物AI的方式
        /// </summary>
        public virtual void PetAI()
        {
        }

        /// <summary>
        /// 用于处理宠物的一些正确与否的存活态，如：主人存续等
        /// </summary>
        public virtual void SimplePetFunction()
        {

        }

        /// <summary>
        /// 序列帧处理，这里推荐直接填入至SimplePetFunction钩子内。
        /// </summary>
        /// <param name="Speed"></param>
        public void SimplePetAnimation(float Speed)
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > Speed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

            }
            if (Projectile.frame >= TotalFrames)
                Projectile.frame = 0;
        }
    }
}
