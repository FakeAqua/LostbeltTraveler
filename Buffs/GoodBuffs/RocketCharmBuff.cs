using LostbeltTraveler.Globals.Database.IDSets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.GoodBuffs
{
    public class RocketCharmBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            ScarletBuffIDSets.IsStatueBuff[Type] = true;

        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.Lostbelt().rocketCharmLevel == 2)
            {
                if (player.miscCounter % 2 == 0)
                {
                    player.ScarletHeal(5);
                }
            }
            else
            {
                if (player.miscCounter % 3 == 0)
                    player.ScarletHeal(5);

            }
            Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.TerraBlade);
        }
    }
}
