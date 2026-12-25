using LostbeltTraveler.Items.Weapons.Executor.ColdSteel;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        private void ResetAcc()
        {
            ExecutionSpeed = 1;
            pocketMirror = false;
            wingmill = false;
            wingsType = -1;
            butterFlyInfiniteFlight = false;
            blackKeyExecutorCriticalChanceAdd = 0;
            wormScarf = false;
            royalGel = false;
            blackKeyExecutorDamageAdd = 0;
            preciousTargetLevel = 0;
            chargeWingsRestore = -1;
            pendantLevel = 0;
            cursorID = -1;
            arcBowLevel = -1;
            wingsChargeType = -1;
            rocketCharmLevel = -1;
            desterrennacht = false;
            gemYoyoStrings = "None";
            manaSavingsJar = 0;
            loveRing = false;
            isBeingLove = false;
            gemYoyoBag = false;
            heartoftheCrystal = false;
            tacticalExecution = false;
            sacarbWings = false;
            blackKeyHeal = 0;
            handOfGods = false;
            blackKeyDefenseBuff = 0;
            artificalManaStar = false;
            executorSwordMarkLevel = -1;
            selfPortraitType = -1;
            souloftheTidalMark = false;
            mayaPumper = false;
            mayaPumperParty = false;
            crimsonCharm = false;
            bitingClaw = false;
            powerLily = false;
            powerLilyVanity = false;
            LightofHorizon = false;
            ankhShieldImmnue = false;
            infiniteBreath = false;
            terraSparkBoostImmnue = false;
            celesitalShellEffect = false;
            cycleMadnessLevel = -1;
            spellBreakerLevel = 0;
            enchantedReaverShark = false;
            enchantedRockfish = false;
            enchantedSawtooth = false;
            enchantedSword = false;
            enchantedSwordfish = false;
            bloodThronCrown = false;
            terraRecipe = false;
            emblemVanguard = false;
            emblemColdSteel = false;
            emblemFirearm = false;
            emblemGalaxy = false;
            combatSlot = false;
            parryShieldType = -1;
            dotMultExtra = 0;
            dotMult = 0;
        }
        private void ResetArmor()
        {
            cowboyExecutor = false;
            floretProtectorExecutor = false;
            raincoatExecutor = false;
            gunwitch = false;
            ignoreDefense = false;
            protectorWaterLeaf = false;
            protectorShiver = false;
            huntwitch = false;
            protectorMoonglow = false;
            diverArmor = false;
            cielImmnuity = false;
            cielSet = false;
            cielInstantKill = false;
            maidReaperArmor = false;
            dragonHunter = false;
            dragonHunterBan = false;
            saintChurch = false;
            wanderingMelee = false;
            timelessTravelerMagic = false;
            plagurbringerRanger = false;
            capriconSummoner = -1;


            adamantiteHeadExecutor = false;
            chlorophyteHeadExecutor = false;
            titaniumHeadExecutor = false;
        }
        private void ResetBuff()
        {
            fruitofEthernity = false;
            infiniteFlightTime = false;
            absoluteZeroBuff = false;
            theBleachingBuff = false;
            daylightDisabledBuff = false;
            giantKillerBuff = false;
            divineKillerBuff = false;

        }
        private void ResetPets()
        {
            goldenAppleEnchanted = false;
            goldenAppleDamageAbsorb = 0;
            goldenAppleEnchantedFully = false;
        }
        public override void ResetEffects()
        {
            climaticHawstringLaserCounter *= (Player.HeldItem.type == ItemType<ClimaticHawstring>()).ToInt();
            creationHat = false;
            critDamageAll = 0;
            critDamageExecutor = 0;
            healingPotionMult = 1;
            iFrameHurtAdd = 0;
            ResetAcc();
            ResetPets();
            ResetArmor();
            ResetBuff();

        }
        public override void UpdateDead()
        {
            flybackhandBuffTime = 0;
            maidReaperHealTime = 0;
            maidReaperReap = false;
            flybackhandBuffTimeCurrent = 0;
            cycleMadnessCrit = 0;
            monkStaffHeal = false;
            galvanizedHandDashCD = 0;
            crimsonScytheAttackCounter = 0;
            KnifeMarkIndex = -1;
            theGreatDipperBuff = false;
            bloodThornCrownHit = 0;
            jellyfishGroupIndex = -1;
            ResetAcc();
            ResetPets();
            ResetArmor();
            ResetBuff();
        }
    }
}
