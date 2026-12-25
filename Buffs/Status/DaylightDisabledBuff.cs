using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.Status
{
    public class DaylightDisabledBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            this.GetLocalization("DisableText");
            this.SetUpStatusBuff(true);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.Lostbelt().daylightDisabledBuff = true;
        }
    }
}
