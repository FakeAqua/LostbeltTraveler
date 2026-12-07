using System.Collections.Generic;
using Terraria.Audio;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core.Cooldowns
{
    public class ScarletCooldownPlayer : ModPlayer
    {
        public List<ScarletCooldown> ActiveCooldown = [];
        public int CurCooldownID;
        /// <summary>
        /// 这个钩子保留，主要是用来绘制CD的出现与消失
        /// <br>目前还没有想好如何呈现给玩家看，因此暂时不做处理</br>
        /// </summary>
        public override void UpdateAutopause()
        {
            if (ActiveCooldown.Count == 0)
                return;
            for (int i = 0; i < ActiveCooldown.Count; i++)
            {
                // 在这里更新FadeInOut是因为保证别的玩家可以正常删除CD
                ActiveCooldown[i].FadeIn();
            }
            ActiveCooldown?.RemoveAll((i) =>
            {
                if (i.Time <= 0 && i.AniProgress <= 0 && i.BeginFadeOut)
                {
                    return true;
                }
                return false;
            });
        }
        public override void PostUpdateMiscEffects()
        {
            if (ActiveCooldown.Count == 0)
                return;
            for (int i = 0; i < ActiveCooldown.Count; i++)
            {
                ActiveCooldown[i].FadeIn();
                if (!ActiveCooldown[i].BeginFadeOut)
                {
                    ActiveCooldown[i].Update(Player);

                    if (ActiveCooldown[i].Time <= 0)
                    {
                        ActiveCooldown[i].BeginFadeOut = true;
                        ActiveCooldown[i].OnKill(Player);
                        if (ActiveCooldown[i].DeactiveSound is not null)
                            SoundEngine.PlaySound(ActiveCooldown[i].DeactiveSound, Player.Center);
                    }
                }
                if (ActiveCooldown[i].Time > 0 && ActiveCooldown[i].CanTickDown())
                    ActiveCooldown[i].Time--;

            }
            ActiveCooldown?.RemoveAll(i =>
            {
                if (i.Time <= 0 && i.AniProgress <= 0 && i.BeginFadeOut)
                    return true;
                return false;
            });
        }
        public override void UpdateDead()
        {
            ActiveCooldown?.RemoveAll(i =>
            {
                return i.CleanOnDeath();
            });
        }
    }
}
