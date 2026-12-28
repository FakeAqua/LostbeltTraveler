using LostbeltTraveler.Globals.Configs;
using LostbeltTraveler.Globals.Database.Interfaces;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Instances.Items
{
    public partial class LostbeltGlobalItems : GlobalItem
    {
        public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if(item.ModItem is not null && item.ModItem is IOverrideInventoryDraw i)
            {
                return false;
            }
            if (overrideVanillaInventoryDraw)
            {
                return false;
            }
            return true;
        }
        public override void PostDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            DrawSpecialIconDisplay(item, spriteBatch, position);
            if(item.ModItem is not null && item.ModItem is IOverrideInventoryDraw inventoryDraw)
            {
Texture2D tex = TextureAssets.Item[item.type].Value;
                spriteBatch.Draw(tex, position, frame, drawColor, inventoryDraw.OverrideRotation, origin, scale * inventoryDraw.OverrideScale, 0, 0);
            }
            if (overrideVanillaInventoryDraw)
            {
                //spriteBatch.EnterHudArea(BlendState.AlphaBlend, SamplerState.PointClamp);
                Texture2D tex = TextureAssets.Item[item.type].Value;
                spriteBatch.Draw(tex, position, frame, drawColor, overrideDrawRotation, origin, scale * overrideScale, 0, 0);
                //spriteBatch.EndHudArea();
            }

            if (LostbeltConfigClient.Instance.DrawIcon && CanDrawGhost && (tintIconDrawLerp) <= .98f)
            {
                Vector2 iconPosition = position + new Vector2(15f * Main.inventoryScale, 15f * Main.inventoryScale);
                float iconScale = 0.31f * simpleImmersiveBackpackValueAlt;
                Rectangle rect = new(0, GhostFrame * 44, 46, 42);
                Vector2 recorigin = new(23, 21);
                Texture2D tex = LostbeltModAssets.ScarletGhost.Value;
                for (int i = 0; i < 6; i++)
                    spriteBatch.Draw(tex, iconPosition + ToRadians(60f * i).ToRotationVector2() * 2f, rect, Color.White.ToAddColor() * (1f - tintIconDrawLerp), 0f, recorigin, iconScale, SpriteEffects.None, 0f);
                spriteBatch.Draw(tex, iconPosition, rect, Color.White * (1f - tintIconDrawLerp), 0f, recorigin, iconScale, SpriteEffects.None, 0f);

            }
            if (LostbeltConfigClient.Instance.DrawIcon && CanDrawIcon && (tintIconDrawLerp) <= 0.98f)
            {
                Vector2 iconPosition = position + new Vector2(15f * Main.inventoryScale, 12f * Main.inventoryScale);
                float iconScale = 0.34f * simpleImmersiveBackpackValueAlt;
                Texture2D tex = LostbeltModAssets.LostbeltJourneyIconLegacy.Value;
                for (int i = 0; i < 6; i++)
                    spriteBatch.Draw(tex, iconPosition + ToRadians(60f * i).ToRotationVector2() * 2f, null, Color.White.ToAddColor() * (1f - tintIconDrawLerp), 0f, tex.Size() / 2f, iconScale, SpriteEffects.None, 0f);
                spriteBatch.Draw(tex, iconPosition, null, Color.White * (1f - tintIconDrawLerp), 0f, tex.Size() / 2f, iconScale, SpriteEffects.None, 0f);
            }
        }
        public void DrawSpecialIconDisplay(Item item, SpriteBatch spriteBatch, Vector2 position)
        {
            if (tintIconDrawLerp <= 0.02f)
                return;
            //缩写。
            float time = (float)Main.timeForVisualEffects;
            //算提示图标的摆动
            float amp = 1.2f;
            float omega = .03f;
            float xOffset = (float)Math.Sin(time * omega) * amp * .7f;
            float yOffset = (float)Math.Cos(time * omega) * amp * 0.5f;
            Vector2 iconPosition = position - new Vector2(10) + new Vector2(xOffset, yOffset);
            iconPosition.Y -= Lerp(5f, 0f, tintIconDrawLerp);
            //算放缩
            float iconScale = Lerp(0.31f, 0.34f, (float)(Math.Abs(Math.Sin(time)))) * simpleImmersiveBackpackValueAlt;
            //算颜色情况
            Color lerpColor = Color.Lerp(Color.White, Color.Silver, (float)Math.Abs(Math.Sin(time * .05f)));
            //最后我们再尝试将其画出
            Texture2D tex = LostbeltModAssets.InvisAsset.Value;
            //这个Type是个打表，用来打表mod内有特殊搭配的物品
            //现在我们没有wiki，因此是得这么做
            if (LocalPlayer.Lostbelt().drawUseableItemIcon != -1)
                tex = TextureAssets.Item[LocalPlayer.Lostbelt().drawUseableItemIcon].Value;
            Vector2 recorigin = tex.Size() / 2f;
            for (int i = 0; i < 8; i++)
                spriteBatch.Draw(tex, iconPosition + ToRadians(60f * i).ToRotationVector2() * 2f, null, Color.White.ToAddColor() * tintIconDrawLerp, 0f, recorigin, iconScale, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, iconPosition, null, lerpColor * tintIconDrawLerp, 0f, recorigin, iconScale, SpriteEffects.None, 0f);
        }

    }
}
