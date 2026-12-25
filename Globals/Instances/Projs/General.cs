using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Projs.Executor.Assistance;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Instances.Projs
{
    public partial class LostbeltGlobalProjs : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool isBounceByAmber = false;
        public int GlobalTargetIndex = -1;
        public bool FirstFrame = false;
        public bool IsHitOnEnablFocusMechanicProj = false;
        public bool ReducedByRaincoat = false;
        /// <summary>
        /// 射弹是否正在启用专注攻击的字段
        /// </summary>
        public bool ExecutionStrike = false;
        public bool ExecutionStrikeManual = false;
        /// <summary>
        /// 当前射弹是否允许使用专注机制，标记用
        /// </summary>
        public bool HasExecutionMechanic = false;
        /// <summary>
        /// 启用了专注机制的射弹是否命中了一次NPC
        /// </summary>
        public bool AddExecutionHit = false;
        public bool DefenderBuff = false;
        public bool countAsFirearm = false;
        public float[] ExtraAI = new float[10];
        public NPC CurStoredTarget = null;


        public override void AI(Projectile projectile)
        {
            Player Owner = Main.player[projectile.owner];
            if (!FirstFrame)
            {
                FirstFrameEffect(projectile);
                FirstFrame = true;
            }

        }
        public override void OnKill(Projectile projectile, int timeLeft)
        {
            Player owner = Main.player[projectile.owner];
        }

        private void FirstFrameEffect(Projectile projectile)
        {
            Player Owner = Main.player[projectile.owner];
            if (Owner.whoAmI != Main.myPlayer)
                return;
            if (Owner.HasProj<DesertKnifeMark>() && projectile.DamageType.CountsAsClass<ExecutorDamageClass>() && projectile.penetrate > 1)
            {
                projectile.penetrate += 2;
            }

        }
    }
}
