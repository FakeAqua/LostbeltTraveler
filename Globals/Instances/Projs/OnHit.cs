using ContinentOfJourney;
using LostbeltTraveler.Buffs.Debuffs;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Globals.Players;
using LostbeltTraveler.Globals.Players.InnerCooldown.Methods;
using LostbeltTraveler.Items.Armor.WesternBoy;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using LostbeltTraveler.Projs;
using LostbeltTraveler.Projs.Executor.Assistance;
using LostbeltTraveler.Projs.General;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Instances.Projs
{
    public partial class LostbeltGlobalProjs : GlobalProjectile
    {
        public bool HasCreatedProj = false;
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            float finalDamage = 1f;
            Player p = Main.player[projectile.owner];
            if (ScarletNPCIDSets.Giant[target.type] && p.Lostbelt().giantKillerBuff)
                finalDamage += BalacingHandler.GiantKillerDamageMult;
            if (ScarletNPCIDSets.DivineNPC[target.type] && p.Lostbelt().divineKillerBuff)
                finalDamage += BalacingHandler.DivineKillerDamageMult;
            if (ScarletNPCIDSets.DaytimeBoss[target.type] && Main.dayTime && p.Lostbelt().daylightDisabledBuff)
                finalDamage += BalacingHandler.DaytimeDisableBossDamageMult;
            modifiers.FinalDamage *= finalDamage;
        }
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player Owner = Main.player[projectile.owner];
            switch (projectile.type)
            {
                case ProjectileID.NightsEdge:
                case ProjectileID.TrueNightsEdge:
                    target.AddBuff(BuffType<ForeverNightBuff>(), 60);
                    break;
            }
            //判定是否为悠悠球
            bool isYoyo = projectile.aiStyle == ProjAIStyleID.Yoyo && projectile.DamageType.CountsAsClass<ExecutorDamageClass>();
            if (HasExecutionMechanic && ((!AddExecutionHit && projectile.numHits < 1) || isYoyo))
            {
                HandleCowboy(Owner, target);
                HandlePendant(Owner, target);
                if (!isYoyo)
                    AddExecutionHit = true;
            }
            HandleMaidReaperOnHit(Owner, projectile, target);
            if (projectile.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                if (Owner.Lostbelt().KnifeMarkIndex == ProjectileType<TearEyeMark>())
                {
                    Owner.Lostbelt().tearEyeBuff = GetSeconds(1);
                }
                if (Owner.Lostbelt().KnifeMarkIndex == ProjectileType<MoltenKnifeMark>() && projectile.type != ProjectileType<MoltenKnifeBoom>() && projectile.type != ProjectileType<MoltenKnifeProj>() && !Owner.HasInnerCooldown(InnerCooldownType.ExecutorKnifeMarkTimer) && HasExecutionMechanic)
                {
                    int dmg = (int)(projectile.originalDamage * MoltenKnife.BoomDamageMult);
                    Owner.AddInnerCooldown(InnerCooldownType.ExecutorKnifeMarkTimer, GetInstance<MoltenKnife>().Item.useTime);
                    Projectile proj = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<MoltenKnifeBoom>(), dmg, 1f, Owner.whoAmI);
                }
                if (Owner.Lostbelt().KnifeMarkIndex == ProjectileType<GrassKnifeMark>() && projectile.type != ProjectileType<GrassKnifePoisonProj>() && projectile.type != ProjectileType<InvisBoom>() && !Owner.HasInnerCooldown(InnerCooldownType.ExecutorKnifeMarkTimer))
                {
                    Owner.AddInnerCooldown(InnerCooldownType.ExecutorKnifeMarkTimer, GetInstance<GrassKnife>().Item.useTime);
                    if (target.HasBuff<GrassPoison>())
                    {
                        foreach (var proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<GrassKnifePoisonProj>())
                                continue;
                            if (proj.owner != Owner.whoAmI)
                                continue;
                            ((GrassKnifePoisonProj)proj.ModProjectile).StackLevel += 1;
                            target.AddBuff(BuffType<GrassPoison>(), GetSeconds(10));
                            proj.timeLeft = GetSeconds(10);
                        }
                    }
                    else
                    {
                        if (!HasCreatedProj)
                        {
                            target.AddBuff(BuffType<GrassPoison>(), GetSeconds(10));
                            int damageValueInstance = 25 * (1 + DownedBossSystem.downedBarrier.ToInt() * 2 + Condition.Hardmode.IsMet().ToInt());
                            Projectile proj = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<GrassKnifePoisonProj>(), damageValueInstance / 5, 0, Owner.whoAmI);
                            HasCreatedProj = true;
                            proj.originalDamage = damageValueInstance;
                            ((GrassKnifePoisonProj)proj.ModProjectile).CurTarget = target;
                        }
                    }
                }
            }
            if (Owner.Lostbelt().KnifeMarkIndex != -1)
                Owner.Lostbelt().KnifeMarkIndex = -1;
        }

        public void HandlePendant(Player owner, NPC target)
        {
            LostbeltPlayer usPlayer = owner.Lostbelt();
            if (owner.Lostbelt().pendantLevel < 1)
                return;
            if (!owner.HeldItem.IsExecutorWeapon())
                return;

        }

        public void HandleCowboy(Player Owner, NPC target)
        {
            if (Owner.Lostbelt().cowboyExecutor && !Owner.HasInnerCooldown(InnerCooldownType.CowboyRevoler))
            {
                int revolverDamage = (int)Owner.GetTotalDamage<ExecutorDamageClass>().ApplyTo(WesternBoyHead.RevolerDamage);
                Projectile proj2 = Projectile.NewProjectileDirect(Owner.GetSource_FromThis(), target.Center, (-Vector2.UnitY).ToRandVelocity(ToRadians(35f), 9f, 11f), ProjectileType<CowboyRevolverProj>(), revolverDamage, 0f, Owner.whoAmI);
                proj2.timeLeft = 300;
                if (target.CanBeChasedBy())
                    ((CowboyRevolverProj)proj2.ModProjectile).CurTarget = target;
                Owner.AddInnerCooldown(InnerCooldownType.CowboyRevoler, 30);
            }
        }

        public void HandleMaidReaperOnHit(Player owner, Projectile proj, NPC target)
        {
            if (owner.Lostbelt().maidReaperArmor && target.IsLegal())
            {
                owner.Lostbelt().maidReaperIndex = target.whoAmI;
            }
        }

    }
}
