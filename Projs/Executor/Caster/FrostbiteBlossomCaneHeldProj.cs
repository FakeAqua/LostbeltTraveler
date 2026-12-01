using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Weapons.Executor.Caster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LostbeltTraveler.Projs.Executor.Caster
{
    public class FrostbiteBlossomCaneHeldProj:ExecutorHeldProj
    {
        public override string Texture => GetInstance<FrostbiteBlossomCane>().Texture;
        public override void ExSD()
        {
            base.ExSD();
        }
        public override void OnExecution()
        {
            base.OnExecution();
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            base.ProjAI();
        }
        public override bool? CanDamage()
        {
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
