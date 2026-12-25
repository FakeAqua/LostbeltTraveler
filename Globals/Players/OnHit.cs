using ContinentOfJourney.Buffs;
using ContinentOfJourney.Projectiles;
using LostbeltTraveler.Buffs.Debuffs;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Globals.Players.InnerCooldown.Methods;
using LostbeltTraveler.Items.Accessories;
using LostbeltTraveler.Items.Armor.FloretProtectorExecutor;
using LostbeltTraveler.Projs.General;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        public float critDamageAll = 0f;
        public float critDamageExecutor = 0;
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (dragonHunter || cielSet)
            {
                hit.DamageType = ExecutorDamageClass.Instance;
            }
            GlobalOnHitNPCWithSomething(target, hit, damageDone);
            if (proj.DamageType.CountsAsClass<RangedDamageClass>())
            {
                PlaguebringerOnHit(proj, target, hit);
            }
            if (proj.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                HuntwitchIgnite(proj, target, hit);
                GlobalExecutorOnHit(target, hit, damageDone);
            }
        }
        public void HuntwitchIgnite(Projectile proj, NPC target, NPC.HitInfo hit)
        {
            if (target.Lostbelt().igniteHuntwitch == 0 && target.IsLegal()&&huntwitch)
            {
                Projectile ignite = Projectile.NewProjectileDirect(proj.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<HuntwitchTrial>(), proj.originalDamage / 2, 0, proj.owner);
                ((HuntwitchTrial)ignite.ModProjectile).CurTarget = target;
                ((HuntwitchTrial)ignite.ModProjectile).PosOffset= (target.height/2f)*Vector2.UnitY;
            }
        }
        public void PlaguebringerOnHit(Projectile proj, NPC target, NPC.HitInfo hit)
        {
            if (plagurbringerRanger && !Player.HasInnerCooldown(InnerCooldownType.PlagurebringerDoT))
            {
                Player.AddInnerCooldown(InnerCooldownType.PlagurebringerDoT, GetSeconds(1) + 30);
                int[] totalBuffCounts = [BuffID.Poisoned, BuffID.Venom, BuffType<PlagueBuff>()];
                int c = (proj.CritChance >= 50).ToInt() + (proj.CritChance >= 100).ToInt() + 1;
                for (int i = 0; i < c; i++)
                {
                    target.AddBuff(totalBuffCounts[i], GetSeconds(3));
                }
                if (hit.Crit)
                {
                    foreach (var tar in Main.ActiveNPCs)
                    {
                        if (!tar.IsLegal())
                            continue;
                        if (tar.Center.DistanceSQ(target.Center) >= LostbeltMethods.TilePixel(16))
                            continue;
                        if (tar == target)
                        {
                            target.Lostbelt().plaguebringerMult = GetSeconds(3);
                        }
                        else
                        {
                            for (int i = 0; i < c; i++)
                            {
                                target.AddBuff(totalBuffCounts[i], GetSeconds(3));
                            }
                        }
                    }
                }
            }

        }
        public void RangdedOnHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (dragonHunter)
            {
                hit.DamageType = ExecutorDamageClass.Instance;
            }
            GlobalOnHitNPCWithSomething(target, hit, damageDone);
        }
        public void ModifyHitGlobal(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (ignoreDefense)
                modifiers.DefenseEffectiveness *= 0;
            float finalDamageMult = 1f;
            float srcDamageMult = 1f;
            srcDamageMult *= FloretProtectorModify(target, ref modifiers);
            finalDamageMult *= SpellBreakerModify(target, ref modifiers);
            modifiers.SourceDamage *= srcDamageMult;
            modifiers.FinalDamage *= finalDamageMult;

        }

        public float FloretProtectorModify(NPC target, ref NPC.HitModifiers modifiers)
        {
            float sourceDamageModify = 1f;
            if (floretProtectorExecutor && modifiers.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                if (protectorShiver)
                {
                    if (Main.rand.NextBool(FloretData.ShiverthornChance))
                        sourceDamageModify += FloretData.ShiverthornDamage;
                }
                if (protectorHerbTimerList[5] > 0)
                {
                    if (Main.rand.NextBool(FloretData.ShiverthornChance))
                        sourceDamageModify += FloretData.ShiverthornExDamage;
                }
            }
            return sourceDamageModify;
        }

        private float SpellBreakerModify(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (spellBreakerLevel > 0 && modifiers.DamageType.CountsAsClass<MeleeDamageClass>())
            {
                int dotTime = GetSeconds(2);
                //先给buff，这里的buff是打表
                switch (spellBreakerLevel)
                {
                    case 1:
                        target.AddBuff(BuffID.OnFire, dotTime);
                        target.AddBuff(BuffID.Poisoned, dotTime);
                        break;
                    case 2:
                        target.AddBuff(BuffID.CursedInferno, dotTime);
                        target.AddBuff(BuffID.Ichor, dotTime);
                        target.AddBuff(BuffID.Venom, dotTime);
                        break;
                    case 3:
                        target.AddBuff(BuffType<DivineFireBuff>(), dotTime);
                        target.AddBuff(BuffType<PlagueBuff>(), dotTime);
                        target.AddBuff(BuffType<VulnerableBuff>(), dotTime);
                        break;
                }
                //这里才开始进判定。
                if (!Player.HasInnerCooldown(InnerCooldownType.SpellBreakerHit))
                {
                    int count = GetDotCounts(target);
                    //先搜……诶。
                    //这里，正式处理最终的结算逻辑
                    if (count != 0)
                    {
                        ScarletSound(SoundID.DD2_SonicBoomBladeSlash, Player.Center);
                        float dotExtra = spellBreakerLevel switch
                        {
                            1 => SpellBreakerSmall.DamageMult,
                            2 => SpellBreaker.DamageMult,
                            3 => SpellBreakerAdvanced.DamageMult,
                            _ => 0,
                        };
                        float bounces = 1 + dotExtra * count;
                        ECSParticle.ShinyCrossStarSmall(target.Center, Vector2.Zero, Color.Orange, 45, 1, 2f, 0);
                        for (int i = 0; i < 32; i++)
                            ECSParticle.TurbulenceShinyOrb(target.Center.ToRandCirclePos(32), 1.2f, RandLerpColor(Color.Orange, Color.OrangeRed), 45, 1, Main.rand.NextFloat(.9f, 1.1f) * .23f, glowMult: .65f);
                        CombatText.NewText(target.Hitbox, Color.PaleGoldenrod, bounces + "x");
                        Player.AddInnerCooldown(InnerCooldownType.SpellBreakerHit, SpellBreaker.Countdown);
                        return bounces;
                    }
                }
            }
            //否则返回1
            return 1;
        }

        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            ModifyCritDamage(target, ref modifiers);
            ModifyHitGlobal(target, ref modifiers);
        }
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            ModifyCritDamage(target, ref modifiers);
            float sourceDamageModify = 1f;
            if (preciousTargetLevel > 0 && modifiers.DamageType.CountsAsClass<RangedDamageClass>() && target.Lostbelt().isUnderPreciousTargetCross > 0)
            {
                if (preciousTargetLevel == 1)
                {
                    sourceDamageModify += (PreciousTarget.ExtraDamage - 1f);
                    if (Main.rand.NextFloat() < PreciousTarget.ChanceToCrit)
                        modifiers.SetCrit();
                }
                if (preciousTargetLevel == 2)
                {
                    sourceDamageModify += (SteadyBreath.ExtraDamage - 1f);
                    if (Main.rand.NextFloat() < SteadyBreath.ChanceToCrit)
                        modifiers.SetCrit();
                }
            }
            if (emblemColdSteel && modifiers.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                float ratios = (float)Utils.GetLerpValue(180, 0, (double)target.defDefense, true);
                float damageMult = Lerp(1, 1 + EmblemColdSteel.MaxDamageMult, ratios);
                sourceDamageModify += damageMult;
            }
            if (theBleachingBuff)
                sourceDamageModify *= .5f;

            modifiers.SourceDamage *= sourceDamageModify;
            ModifyHitGlobal(target, ref modifiers);
        }
        public void ModifyCritDamage(NPC target, ref NPC.HitModifiers modifiers)
        {
            float totalCritsBonus = 0f;
            if (creationHat && modifiers.DamageType.CountsAsClass(DamageClass.Magic))
            {
                //将所有伤害直接设置为暴击类型，这里先过暴击情况
                modifiers.SetCrit();
                //而后开始依据当前的暴击率设置需要的暴击伤害
                //首先将溢出的暴击概率等价转化
                float baseCritsbuff = Math.Max(0f, GetWantedCrits<MagicDamageClass>());
                //转化成功后，将值/2f，取暴击率的1/2（即20%-> 10%)
                baseCritsbuff /= 2f;
                //最后。直接将暴击伤害设置
                totalCritsBonus += (baseCritsbuff / 100f);
            }
            if (modifiers.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                totalCritsBonus += critDamageExecutor;
            }
            if (spellBreakerLevel > 1 && Player.HasInnerCooldown(InnerCooldownType.SpellBreakerHit) && modifiers.DamageType.CountsAsClass<MeleeDamageClass>())
                totalCritsBonus += .1f;
            totalCritsBonus += critDamageAll;
            modifiers.CritDamage += totalCritsBonus;

        }
        public float GetWantedCrits<Type>() where Type : DamageClass
        {
            return (Player.GetTotalCritChance<Type>() + 4f - 100f);
        }
        public int CurHit = 0;
        public void GlobalExecutorOnHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (maidReaperArmor && target.IsLegal())
            {
                maidReaperIndex = target.whoAmI;
            }
            if (arcBowLevel < 1)
            {
                if (Player.statMana < (int)(Player.statManaMax2 * .95f))
                {
                    switch (arcBowLevel)
                    {
                        case 1:
                            Player.statMana += 2;
                            Player.ManaEffect(2);
                            break;
                        case 2:
                            Player.statMana += 3;
                            Player.ManaEffect(3);
                            break;
                        case 3:
                            Player.statMana += 5;
                            Player.ManaEffect(5);
                            break;
                    }
                }
            }
        }
        public void GlobalOnHitNPCWithSomething(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (desterrennacht && !Player.HasInnerCooldown(InnerCooldownType.DesterrennachtHit))
            {
                target.AddBuff(BuffType<CursedHeavy>(), GetSeconds(60));
                Player.AddBuff(BuffType<CursedHeavy>(), GetSeconds(60));
                if (target.Lostbelt().cursedHeavyStack == 0)
                    target.Lostbelt().cursedHeavyStack = 1;
                if (desterrannachtStack == 0)
                {
                    CombatText.NewText(Player.Hitbox, Color.Azure, $"(-{0.25 * desterrannachtStack}/帧)", false, true);
                    desterrannachtStack = 1;
                }
                target.AddBuff(BuffType<DeathTimer>(), GetSeconds(5));
                Player.AddInnerCooldown(InnerCooldownType.DesterrennachtHit, 60);
            }
            if (sacarbWings)
            {
                target.AddBuff(BuffType<TheBleachingBuff>(), GetSeconds(5));
            }
            if (selfPortraitType == -2)
            {
                target.Lostbelt().isPotraitTimer = GetSeconds(5);
                target.Lostbelt().potraityDoT = dotMult;
                int c = GetDotCounts(target);
                if (c > 0 && !Player.HasInnerCooldown(InnerCooldownType.SelfPortraitHeal))
                {
                    Main.NewText(c);
                    Player.Heal(c);
                    Player.AddInnerCooldown(InnerCooldownType.SelfPortraitHeal, GetSeconds(1));
                }
            }
            if (selfPortraitType > 0)
            {
                target.Lostbelt().isPotraitTimer = GetSeconds(5);
                float extraDoTDamage = dotMultExtra;
                if (selfPortraitType == ItemType<SelfPortraitoftheBleachingOne>() || selfPortraitType == ItemType<SelfPortraitoftheJourney>())
                    target.AddBuff(BuffType<TheBleachingBuff>(), GetSeconds(1));
                target.Lostbelt().potraityDoT = dotMult;
                int c = GetDotCounts(target);
                if (c > 0)
                {
                    target.Lostbelt().potraityDoT += c * extraDoTDamage;
                    if (selfPortraitType == ItemType<SelfPortraitoftheJourney>() && !Player.HasInnerCooldown(InnerCooldownType.SelfPortraitHeal))
                    {
                        Player.AddInnerCooldown(InnerCooldownType.SelfPortraitHeal, 40);
                        Player.Heal(c);
                    }
                }
            }
            if (cycleMadnessLevel > 0 && !Player.HasInnerCooldown(InnerCooldownType.CycleMadnessHit))
            {
                Projectile.NewProjectileDirect(Player.GetSource_FromThis(), target.ToRandRec(), RandVelTwoPi(.5f, 1.1f) * 25f, ProjectileType<CycleMadnessStar>(), 0, 0, Player.whoAmI);
                Player.AddInnerCooldown(InnerCooldownType.CycleMadnessHit, 30);
            }
        }
        public int GetDotCounts(NPC target)
        {
            int k = 0;
            for (int i = 0; i < target.buffType.Length; i++)
            {
                if (k >= dotMultCount)
                    break;
                int buff = target.buffType[i];
                if (target.buffTime[i] <= 0)
                    continue;
                if (buff <= 0)
                    continue;
                if (LostbeltList.DebuffListTarget.Contains(buff))
                    k += 1;
            }
            return k;
        }
    }
}
