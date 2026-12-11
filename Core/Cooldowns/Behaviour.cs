using LostbeltTraveler.Globals.Players.InnerCooldown.Methods;
using ReLogic.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core.Cooldowns
{
    /// <summary>
    /// 冷却系统
    /// <br>这里的冷却系统一般用于“有意”外显给予给玩家查阅，也就是一些状态效果</br>
    /// <br>对于部分小型内容，比如说攻击冷却这种内置CD，不推荐在这里无脑创建</br>
    /// <br>更推荐使用<see cref="InnerCooldownMethod.AddInnerCooldown(Player, InnerCooldownType, int)"/>方法</br>
    /// </summary>
    public abstract class ScarletCooldown : ModType
    {
        public int Type;
        public int Time;
        public int MaxTime;
        public bool Buff = true;
        public bool Debuff = false;
        public bool StatusBuff = false;
        public virtual Color BackgroundColor => Color.Lerp(Color.Black, Color.White, .1f);
        public virtual string Texture => (GetType().Namespace + "." + GetType().Name).Replace('.', '/');
        public virtual LocalizedText DisplayName()
        {
            Language.GetOrRegister("Mods.LostbeltTraveler.Cooldown." + Name + ".Description");
            LocalizedText v = Language.GetOrRegister("Mods.LostbeltTraveler.Cooldown." + Name + ".DisplayName");
            return v;
        }
        public virtual void OnRegister()
        {

        }
        public virtual bool CanTickDown()
        {
            return true;

        }
        public virtual SoundStyle? ActiveSound => null;
        public virtual SoundStyle? DeactiveSound => null;
        /// <summary>
        /// CD刚创建时执行的行为
        /// </summary>
        /// <param name="player"></param>
        public virtual void OnSpawn(Player player) { }
        /// <summary>
        /// CD更新期间执行什么行为
        /// </summary>
        /// <param name="player"></param>
        public virtual void Update(Player player) { }
        /// <summary>
        /// 如果直接被摧毁的方法，这个方法不会经过消亡
        /// </summary>
        /// <param name="player"></param>
        public virtual void OnDestroy(Player player) { }
        /// <summary>
        /// 自然消亡时执行的方法
        /// </summary>
        /// <param name="player"></param>

        public virtual void OnKill(Player player) { }
        public virtual bool CleanOnDeath()
        {
            return true;
        }
        protected sealed override void Register()
        {
            Type = ScarletCooldownManager.CooldownCollection.Count;
            OnRegister();
            if (!ScarletCooldownManager.CooldownCollection.Contains(this))
                ScarletCooldownManager.CooldownCollection.Add(this);
            DisplayName();
            ScarletCooldownManager.CooldownTexture.Add(Request<Texture2D>(Texture));
            ScarletCooldownManager.CooldownTextureOutLine.Add(Request<Texture2D>(Texture_OutLine));
        }

        //下方便是用于绘制的内容
        public float Opacity;
        public float Scale;
        public int AniProgress;
        public bool MouseHover;
        public bool BeginFadeOut;
        public Vector2 DrawPosition;
        public virtual Rectangle OverLayerRec => new Rectangle(0, 0, 43, 47);
        /// <summary>
        /// request就行了，省点内存
        /// </summary>
        public virtual string Texture_OutLine => (GetType().Namespace + "." + GetType().Name + "_OutLine").Replace('.', '/');
        public virtual bool PreDraw()
        {
            return true;
        }
        public virtual bool PreDrawTime(DynamicSpriteFont MGRFont)
        {
            return true;
        }
        public virtual bool PreDrawBloom()
        {
            return true;
        }
        public virtual void PostDraw()
        {
            Texture2D texture = ScarletCooldownManager.CooldownTexture[Type].Value;
            Main.spriteBatch.Draw(texture, DrawPosition, null, Color.White, 0f, texture.Size() / 2, 1f, SpriteEffects.None, 0f);
        }
        /// <summary>
        /// 需要在<see cref="Player"/>类调用
        /// </summary>
        public virtual void FadeIn()
        {
            if (BeginFadeOut)
            {
                if (AniProgress > 0)
                    AniProgress--;
            }
            else
            {
                if (AniProgress < 30)
                    AniProgress++;
            }
            Opacity = Utils.GetLerpValue(0, 30, AniProgress, true);
        }
        public virtual void UpdateHover()
        {
            if (MouseHover)
            {

            }
            else
            {

            }
        }
    }
}
