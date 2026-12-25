using ContinentOfJourney.Items;
using LostbeltTraveler.Buffs.Status;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Accessories;
using LostbeltTraveler.Items.Armor;
using LostbeltTraveler.Items.Weapons.Ranged;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void ModifyWeaponCrit(Item item, ref float crit)
        {
            if (dragonHunter && !item.DamageType.CountsAsClass<ExecutorDamageClass>())
            {
                crit = Player.GetTotalCritChance<ExecutorDamageClass>();
            }
            if (EnchantedBundle() && item.type == ItemID.EnchantedSword)
            {
                crit += 30;
            }
            if (cycleMadnessLevel > 0)
            {
                int critCounts = cycleMadnessCrit * cycleMadnessLevel;
                if (critCounts > CycleMadness.MaxCrits * cycleMadnessLevel)
                    critCounts = CycleMadness.MaxCrits * cycleMadnessLevel;
                crit = critCounts;
            }
        }
        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            int totalReduce = 0;

            if (CreationHat.Staffs.Contains(item.type))
            {
                totalReduce += 3;
            }
            if (artificalManaStar)
            {
                totalReduce += 1;
            }
            if (heartoftheCrystal)
            {
                int curMana = item.mana - totalReduce;
                if (curMana > 1)
                {
                    reduce -= heartoftheCrystalManaCounts * HeartoftheCrystal.ReduceMana;
                }
            }
            reduce -= totalReduce;
        }
        //潜在的问题是，这里实际上有可能因为写法差异导致出现多乘区
        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (dragonHunter && !item.DamageType.CountsAsClass<ExecutorDamageClass>() && !item.DamageType.CountsAsClass<GenericDamageClass>() && item.damage > 0)
            {
                ApplyWeaponDamageMult(ref damage, item.damage, ExecutorDamageClass.Instance, 1);
            }
            if (creationHat && item.DamageType.CountsAsClass<MagicDamageClass>() && CreationHat.Staffs.Contains(item.type))
                ApplyWeaponDamageMult(ref damage, item.damage, DamageClass.Magic, 10);
            if (creationHat && item.type == ItemType<OnyxStaff>())
                ApplyWeaponDamageMult(ref damage, item.damage, DamageClass.Magic, 5);
            if (EnchantedBundle() && item.type == ItemID.EnchantedSword)
            {
                ApplyWeaponDamageMult(ref damage, item.damage, DamageClass.Melee, 15f);
            }
        }
        public override void ModifyItemScale(Item item, ref float scale)
        {
            if (EnchantedBundle() && item.type == ItemID.EnchantedSword)
            {
                scale *= 3;
            }

            base.ModifyItemScale(item, ref scale);
        }
        public override float UseSpeedMultiplier(Item item)
        {
            if (EnchantedBundle() && item.type == ItemID.EnchantedSword)
            {
                return 2.5f;
            }

            return base.UseSpeedMultiplier(item);
        }
        public override float UseTimeMultiplier(Item item)
        {
            return base.UseTimeMultiplier(item);
        }
        public void ApplyWeaponDamageMult(ref StatModifier damage, int originalDamage, DamageClass damageClass, float mult)
        {
            damage = StatModifier.Default;
            float ratios = Player.GetDamageBonusRatio(originalDamage, damageClass);
            damage *= (1 + ratios);
            damage *= mult;
        }
        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (EnchantedBundle() && item.type == ItemID.EnchantedSword)
            {
                for (int i = 0; i < (7); i++)
                {
                    Vector2 randomVelocity = velocity.ToSafeNormalize().RotatedByRandom(ToRadians(12.5f)) * Main.rand.NextFloat(0.88f, 1.12f);
                    Projectile proj = Projectile.NewProjectileDirect(source, position, randomVelocity * item.shootSpeed, type, damage, knockback, Player.whoAmI);
                }
            }
            return base.Shoot(item, source, position, velocity, type, damage, knockback);
        }
        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.DamageType.CountsAsClass<RangedDamageClass>() && item.consumable && Player.HasItem(ItemType<VineStone>()) && item.type != ItemType<VineStone>())
            {
                int i = Player.FindItem(ItemType<VineStone>(), Player.inventory);
                if (i != -1)
                {
                    Item stone = Player.inventory[i];
                    if (stone.stack > 0)
                    {
                        Player.inventory[i].stack--;
                        int dmg = Player.GetWeaponDamage(stone);
                        Projectile.NewProjectileDirect(Player.GetSource_FromThis(), position, velocity.ToSafeNormalize() * stone.shootSpeed, stone.shoot, dmg, stone.knockBack, Player.whoAmI);
                    }
                }
            }
            base.ModifyShootStats(item, ref position, ref velocity, ref type, ref damage, ref knockback);
        }
        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            healValue = (int)(healValue * healingPotionMult);
            if (!crimsonCharm)
                return;
            if (item.healLife <= 0)
                return;
            int maxLife = Player.statLifeMax2;
            bool hasOverSatu = Player.HasBuff<CrimsonCharmBuff>();
            if (!hasOverSatu)
            {
                healValue = maxLife;
                return;
            }
            float percent = 1f - GreedyMask.MinusRatios * crimsonCharmReduceTime;
            if (percent < 0f)
                percent = 0;
            healValue = (int)(maxLife * percent);
            if (healValue < GreedyMask.MininumHeal)
                healValue = GreedyMask.MininumHeal;
        }

        public override void GetHealMana(Item item, bool quickHeal, ref int healValue)
        {
            float percent = 1f;
            if (artificalManaStar)
            {
                percent -= 0.15f;
            }
            if (percent != 1f)
            {
                healValue = (int)(healValue * percent);
            }
        }
    }
}
