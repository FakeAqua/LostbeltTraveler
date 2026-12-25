using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Executor;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.GoodBuffs
{
    public class BlackKeyExecutionBuff : ModBuff
    {
        public int Defense = 30;
        public float Damage = .1f;
        public override void SetStaticDefaults()
        {
            ScarletBuffIDSets.IsStatueBuff[Type] = true;

        }
        public override LocalizedText Description => base.Description.WithFormatArgs("+" + Defense, Damage.ToPercent());
        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            //base.ModifyBuffText(ref buffName, ref tip, ref rare);
            rare = ItemRarityID.Cyan;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.Lostbelt().blackKeyDefenseTrigger = true;
            player.statDefense += Defense;
            player.GetDamage<ExecutorDamageClass>() += Damage;
            player.GetCritChance<ExecutorDamageClass>() += (int)(Damage * 100);
            player.Lostbelt().critDamageExecutor += Damage;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
        }
    }
}
