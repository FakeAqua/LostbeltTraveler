using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Weapons.Executor.Caster;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Caster
{
    public class FrostbiteBlossomCaneHeldSword : ExecutorHeldProj
    {
        public override string Texture => GetInstance<FrostbiteBlossomCaneHeldProj>().Texture;
        public override int OriginalItemID => ItemType<FrostbiteBlossomCane>();
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            base.ExSD();
        }
        public override void ProjAI()
        {
            base.ProjAI();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}
