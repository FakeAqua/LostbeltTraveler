using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.NPCs.Enemy.CelestialPillar
{
    public class Gazer:ModNPC
    {
        public override string Texture => AssetsMatcher.NPCs.Enemy + Name;
        public ref float Timer => ref NPC.ai[0];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 3;
        }
        public int LaserDirection = -2;
        public override void SetDefaults()
        {
            NPC.damage = 70;
            NPC.width = NPC.height = 36;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.HitSound = SoundID.NPCDeath39;
            NPC.defense = 30;
            NPC.knockBackResist = .2f;
            NPC.lifeMax = 1500;
            NPC.noGravity = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
        }
        public override void AI()
        {
            NPC.TargetClosest();
            Player target = null;
            if (NPC.HasValidTarget)
            {
                target = Main.player[NPC.target];
                NPC.rotation = NPC.rotation.AngleTowards(NPC.Center.GetNormalVector2(target.Center).ToRotation(), .2f);
                if(LaserDirection == -2)
                {
                    int getDirection = -(NPC.Center.X - target.Center.X > 0).ToDirectionInt();
                }
                Vector2 targetPos = NPC.direction * Vector2.UnitX * 300 + target.Center;
                NPC.velocity += NPC.Center.GetNormalVector2(targetPos);
            }
        }
        public SpriteBatch SB { get => Main.spriteBatch; }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 drawPos = NPC.Center - Main.screenPosition;
            SB.Draw(tex, drawPos, NPC.frame, drawColor, NPC.rotation, NPC.frame.Size() / 2f + Vector2.UnitY * 16f, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            NPC.frame.Y = (int)(NPC.frameCounter / 10 % 3) * frameHeight;
            base.FindFrame(frameHeight);
        }
        public override void OnKill()
        {
            base.OnKill();
        }
    }
}
