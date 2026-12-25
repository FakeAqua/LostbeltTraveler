using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Cooldowns;
using LostbeltTraveler.Core;
using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Useables;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        /// <summary>
        /// <para>是否允许手动处决模式</para>
        /// <para>用于标识玩家全局的处决能力类型</para>
        /// </summary>
        public bool tacticalExecution = false;
        /// <summary>
        /// 强制手动处决的标记
        /// <br>这个只考虑给<see cref="AxeCharm"/>使用，在结果上等同于<see cref="tacticalExecutionManual"/></br>
        /// </summary>
        public bool tacticalExecutionManual = false;
        /// <summary>
        /// 手动处决模式的预输入帧
        /// </summary>
        public int tacticalExecutionInputCache = 0;
        /// <summary>
        /// 处决字段存储的核心字典。
        /// <br><see langword="Key"/>键为武器的ID，而<see langword="Value"/>值为当前键值下的处决进程</br>
        /// </summary>
        public Dictionary<int, float> ExecutionListStored = new Dictionary<int, float>();
        /// <summary>
        /// 部分武器的处决攻击为强化自身的性能，这个字典便用于对这类处决的存储管理
        /// <br>该字典专门用于处理“时长”类的管理</br>
        /// <br><see langword="Key"/>键为强化中的武器ID，而<see langword="Value"/>值则为对应键值下的持续时间</br>
        /// </summary>
        public Dictionary<int, int> ExecutionBuffTimeStored = new Dictionary<int, int>();
        public bool hasSendExecutionTint = false;
        public bool CanExecutionStrike = false;
        public bool OnExecution = false;
        /// <summary>
        /// 支援道具-投刀类的支援效果标记
        /// <br>这个标记主要直接存储的是Projectile.type，即射弹类型</br>
        /// <br>会在<see cref="ResetEffects"/>常态重置为-1,在<see cref="PostUpdate"/>的位置进行实际的效果添加（包括对应的射弹生成）</br>
        /// <br>一般对于投掷小刀而言，需要在每个标记射弹初始化的时候传入这个type，然后在AI里面去检查这个index是否与当前的射弹相同</br>
        /// </summary>
        public int KnifeMarkIndex = -1;
        /// <summary>
        /// 总的武器增强Timer
        /// <br>只有这个值为0，才会更新下方的index，下方的index则用于确认是否与玩家当前手持的index为同一个</br>
        /// <br>因此，你可以通过这个东西来多地操作一些需要特殊增强的武器。</br>
        /// </summary>
        public int GeneralWeaponBuffTimer = 0;
        /// <summary>
        /// 处决进程叠加速率
        /// <br>>0的值为增加百分之多少的速率</br>
        /// </summary>
        public float ExecutionSpeed = 1f;
        public int CacheTriggerExecutionHit = -1;
        public void OnEnterWorldReset()
        {
            //每次进入世界的时候初始化这个列表
            ExecutionListStored = new Dictionary<int, float>(LostbeltList.ExecuteRequests);
            for (int i = 0; i < ExecutionListStored.Count; i++)
                ExecutionListStored[i] = 0;
        }
        public void ResetExecutorCheck()
        {
            if (Player.HeldItem.IsWeapon())
            {
                CanExecutionStrike = Player.CheckExecution(Player.HeldItem.type);
                if (tacticalExecution || tacticalExecutionManual)
                {
                    if (Player.CheckCurWeaponExecution(Player.HeldItem.type))
                    {
                        if (!hasSendExecutionTint)
                        {
                            SoundEngine.PlaySound(SoundID.Item35 with { MaxInstances = 0 }, Player.Center);
                            hasSendExecutionTint = true;
                        }
                    }
                    else
                        hasSendExecutionTint = false;
                }
                else
                    hasSendExecutionTint = false;
            }
        }
        public void UpdateOnExecutionStrike()
        {
            if (!Player.HeldItem.IsExecutorWeapon())
            {
                OnExecution = false;
                return;
            }
            if (CanExecutionStrike && !OnExecution)
            {
                CacheTriggerExecutionHit = Player.HeldItem.type;
                OnExecution = true;
            }
            if (OnExecution && !CanExecutionStrike && CacheTriggerExecutionHit == Player.HeldItem.type)
            {
                OnExecution = false;
                CacheTriggerExecutionHit = -1;
                ArcBowTrigger();
                RocketCharmTrigger();
                BlackKeyTrigger();

            }
        }
        public void ArcBowTrigger()
        {
            if (arcBowLevel < 1)
                return;
            ScarletSound(LostbeltSoundAssets.Misc_ManaTransform, Player.Center);
            arcBowAdding = 0;
            for (int i = 0; i < 16; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.HallowedWeapons);
            }
            arcBowTrigger = true;
        }
        public void RocketCharmTrigger()
        {
            if (rocketCharmLevel < 1)
                return;
            if (Player.HasBuff<RocketCharmBuff>())
                return;
            if (Player.HasCooldown<RocketCharmCooldown>())
                return;
            if (Player.statLife >= (int)(Player.statLifeMax2 * (rocketCharmLevel == 1 ? .15f : .3f)))
                return;
            ScarletSound(LostbeltSoundAssets.Heal_Minor, Player.Center);
            int sec = rocketCharmLevel == 1 ? 60 : 45;
            Player.AddCooldown(ScarletContent.CooldownType<RocketCharmCooldown>(), GetSeconds(sec));
            Player.AddBuff(BuffType<RocketCharmBuff>(), GetSeconds(2));
        }
        public void BlackKeyTrigger()
        {
            if (!cielSet)
                return;
            if (Player.HasBuff<BlackKeyExecutionBuff>())
                return;
            ScarletSound(LostbeltSoundAssets.GrabCharge, Player.Center);
            Player.AddBuff(BuffType<BlackKeyExecutionBuff>(), GetSeconds(5));
            for (int i = 0; i < 30; i++)
            {
                ECSParticle.TurbulenceShinyOrb(Player.ToRandRec(), Main.rand.NextFloat(.9f, 1.1f) * 2f, Color.White, 50, 1, .2f);
            }
        }
    }
}
