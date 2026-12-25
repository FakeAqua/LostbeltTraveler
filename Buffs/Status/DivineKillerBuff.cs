using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Buffs.Status
{
    public class DivineKillerBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            this.SetUpStatusBuff(true);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
        }
    }
}
