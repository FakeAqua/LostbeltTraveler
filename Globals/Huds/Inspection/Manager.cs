using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Huds.Inspection
{
    public class InspectionManager : ModSystem
    {
        public static int InsceptItemID = -1;
        public static int PlayerIndex = -1;
        public static bool DrawFadeOut;
        public static bool DrawFadeIn;
        public static float GeneralOffset = 0;
        public static float GeneralOpacity = 0;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            GeneralOpacity = 0;
            InsceptItemID = -1;
        }
        public override void OnWorldLoad()
        {
            GeneralOpacity = 0;
            InsceptItemID = -1;
        }
        public override void Unload()
        {
            base.Unload();
        }

        public static void DrawInspectionHud(On_Main.orig_DrawInterface_41_InterfaceLogic4 orig)
        {
            orig();
            if (Main.dedServ || Main.gameMenu)
                return;
            if (InsceptItemID == -1)
                return;
            if (PlayerIndex == -1)
                return;
            if (GeneralOpacity < .02f)
                return;
            Item item = ContentSamples.ItemsByType[InsceptItemID];
            if (item.IsAir)
                return;
            //最后画出来
            Vector2 pos = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
            Rectangle rec = Utils.CenteredRectangle(pos, new Vector2(Main.screenWidth, Main.screenHeight));
            Texture2D tex = LostbeltModAssets.Texture_WhiteCube.Value;
            Main.spriteBatch.Draw(tex, pos, rec, Color.Lerp(Color.Black, Color.Black, 0.65f) with { A = 200 } * GeneralOpacity, 0, tex.Size() / 2, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), 0, 0);

            tex = TextureAssets.Item[item.type].Value;
            DrawAnimation instanced = Main.itemAnimations[item.type];
            Main.spriteBatch.EnterHudArea(BlendState.AlphaBlend, SamplerState.PointClamp);
            Texture2D background = LostbeltModAssets.Hud_Inspection.Value;
            for(int i =0;i<6;i++)
            Main.spriteBatch.Draw(background, pos-((TwoPi/6f*i).ToRotationVector2()*1.12f+ (Vector2.UnitY*.3f))*GeneralOffset, null, Color.White.ToAddColor() *.85f* GeneralOpacity*GeneralOpacity, 0, background.Size() / 2f, GeneralOffset*1f, 0, 0);
            Main.spriteBatch.Draw(background, pos, null, Color.White * GeneralOpacity, 0, background.Size() / 2f, GeneralOffset, 0, 0);
            pos -= Vector2.UnitY * 20*GeneralOffset;
            Vector2 shadowpos = pos+ new Vector2(1.251f,1.25f)*GeneralOffset;

            float bgW = background.Width * GeneralOffset;
            float bgH = background.Height * GeneralOffset;
            float paddings = .20f;
            float drawWidth = bgW * (1 - paddings * 2f);
            float drawHeight = bgH* (1 - paddings * 2f);


            if (instanced is not null)
            {
                instanced.Update();
                Rectangle frame = instanced.GetFrame(tex);
                float scale = MathF.Min(drawWidth / frame.Width, drawHeight / frame.Height);
                Main.spriteBatch.Draw(tex, shadowpos, frame, Color.Black * .55f* GeneralOpacity, 0, frame.Size() / 2f, scale, 0, 0);
                Main.spriteBatch.Draw(tex, pos, frame, Color.White * GeneralOpacity, 0, frame.Size() / 2f, scale, 0, 0);
            }
            else
            {
                float scale = MathF.Min(drawWidth / tex.Width, drawHeight / tex.Height);
                Main.spriteBatch.Draw(tex, shadowpos, null, Color.Black * .55f* GeneralOpacity, 0, tex.Size() / 2f, scale, 0, 0);
                Main.spriteBatch.Draw(tex, pos, null, Color.White * GeneralOpacity, 0, tex.Size() / 2f, scale, 0, 0);
            }
            Main.spriteBatch.EndHudArea();
        }
        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.dedServ)
                return;
            Player localPlayer = Main.LocalPlayer;
            if (!Main.playerInventory)
            {
                Fadeingout();
                return;
            }
            if (!localPlayer.Lostbelt().IsInsecpting)
            {
                Fadeingout();
                return;
            }
            PlayerIndex = localPlayer.whoAmI;
            InsceptItemID = localPlayer.Lostbelt().InsecptingItemID;
            GeneralOpacity = Lerp(GeneralOpacity, 1f, .32f);
            if (Main.keyState.PressingShift())
                GeneralOffset = 1;
            if (PlayerInput.ScrollWheelDelta > 0)
            {
                GeneralOffset = Lerp(GeneralOffset, 3f, .3f);

            }
            else if (PlayerInput.ScrollWheelDelta < 0)
            {
                GeneralOffset = Lerp(GeneralOffset, 1f, .3f);

            }
            GeneralOffset = Clamp(GeneralOffset, 1f, 3f);

            if (GeneralOpacity > .98f)
                GeneralOpacity = 1;

        }
        public void Fadeingout()
        {
            GeneralOpacity = Lerp(GeneralOpacity, 0f, 0.32f);
            if (GeneralOpacity <= .02f)
            {
                PlayerIndex = -1;
                InsceptItemID = -1;
                GeneralOpacity = 0;
            }
        }
    }
}
