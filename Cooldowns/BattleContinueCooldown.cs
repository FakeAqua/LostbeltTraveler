using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Globals.Players.InnerCooldown.Methods;
using ReLogic.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace LostbeltTraveler.Cooldowns
{
    public class BattleContinueCooldown : ScarletCooldown
    {
        public override string Texture_OutLine => LostbeltModAssets.InvisAsset.Path;
        public override void Update(Player player)
        {
            if (player.HasInnerCooldown(InnerCooldownType.BattleContinue))
            {
                player.GetDamage<GenericDamageClass>() += .1f;
            }
            else
            {

            }
            base.Update(player);
        }
        public override bool PreDrawTime(DynamicSpriteFont MGRFont)
        {
            string v = Main.LocalPlayer.HasInnerCooldown(InnerCooldownType.BattleContinue) ? "0" : "1";
            Vector2 stringSize = ChatManager.GetStringSize(MGRFont, v, Vector2.One);
            ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, MGRFont, v, DrawPosition + new Vector2(0, 24), Color.White, 0, stringSize / 2f, new Vector2(1) * .4f);
            return false;
        }
        public override void OnKill(Player player)
        {
            base.OnKill(player);
        }
    }
}
