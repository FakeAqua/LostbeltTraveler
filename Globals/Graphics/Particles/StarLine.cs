using LostbeltTraveler.Core.ParticleSystem;
using Terraria;

namespace LostbeltTraveler.Globals.Graphics.Particles
{
    public class StarLine : BaseParticle
    {
        public int TextureStyle;
        public float rotSpeed;
        public float BeginScale;
        public override BlendState UseBlendStateID => BlendState.Additive;
        public StarLine(Vector2 position, float rot, Color color, int lifetime, float scale, float opacity)
        {
            Position = position;
            Rotation = rot;
            DrawColor = color;
            Lifetime = lifetime;
            BeginScale = scale;
            Scale = scale;
            Opacity = opacity;
        }
        public override void OnSpawn()
        {
            TextureStyle = Main.rand.Next(0, 3);
            rotSpeed = Main.rand.NextBool() ? -0.005f : 0.005f;
        }
        public override void Update()
        {
            Rotation += rotSpeed;
            float threshold = .5f;
            if (LifetimeRatio < threshold)
            {
                float p = Utils.GetLerpValue(0, threshold, LifetimeRatio, true);
                Scale = Lerp(0f, BeginScale, EaseOutCubic(p));
            }
            else
            {
                float p = Utils.GetLerpValue(threshold, 1f, LifetimeRatio, true);
                Scale = Lerp(BeginScale, 0f, EaseInCubic(p));
            }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            Texture2D texture = LostbeltModAssets.Particle_StarLine.Value;
            Rectangle frame = texture.Frame(3, 1, TextureStyle, 0);
            Vector2 ori = frame.Size() / 2f;
            spriteBatch.Draw(texture, Position - Main.screenPosition, frame, DrawColor * Opacity, Rotation, ori, Scale, SpriteEffects.None, 0);

        }
    }
}
