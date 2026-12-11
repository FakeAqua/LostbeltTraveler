using LostbeltTraveler.Buffs.Debuffs;
using LostbeltTraveler.Buffs.Whips;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Instances.NPCs
{
    public partial class LostbeltGlobalNPCs : GlobalNPC
    {
        public int summonFlatDamage = 0;
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
                return;
            var pTagMult = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
            modifiers.FlatBonusDamage += summonFlatDamage * pTagMult;
            for (int i = 0; i < npc.buffType.Length; i++)
            {
                if (npc.buffType[i] == BuffType<EmberstarLashBuff>())
                {
                    modifiers.ScalingBonusDamage += EmberstarLashBuff.TagDamageMultipler * pTagMult;
                    npc.RequestBuffRemoval(BuffType<EmberstarLashBuff>());
                }
            }
            summonFlatDamage = 0;
        }
        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (theBleachingBuffEnemy)
            {
                modifiers.FinalDamage *= TheBleachingBuff.HitDamageMultEnemy;
            }
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (inHorror)
            {
                modifiers.SourceDamage *= (1 + DeathTimer.ExtraDamage);
            }
            if (absoluteZeroBuffEnemy)
            {
                modifiers.SourceDamage *= (1 + AbsoluteZeroBuff.BadDamageMult);
            }
            if (theBleachingBuffEnemy)
            {
                modifiers.DefenseEffectiveness *= 0;
            }
        }

    }
}
