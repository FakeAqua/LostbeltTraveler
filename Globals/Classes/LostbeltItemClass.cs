using LostbeltTraveler.Globals.Handlers;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Classes
{
    public abstract class LostbeltItemClass : ModItem, ILocalizedModType
    {
        public virtual string AssetPath => string.Empty;
        //力竭了
        public new string LocalizationCategory => $"Items.{AssetPath.LocalizedHelper()}";
        public override string Texture => AssetPath + GetType().Name;
        public override void SetDefaults()
        {
            Item.width = Item.height = 16;
            Item.Lostbelt().CanDrawIcon = true;
            ExSD();
        }
        public virtual void ExSD() { }
    }
    public abstract class LostbeltItemClassAlt : ModItem, ILocalizedModType
    {
        public virtual string Matcher => string.Empty;
        public new string LocalizationCategory => AssetsMatcher.Items.LocalizedHelper(Matcher);
        public override string Texture => Matcher + Name;
        public override void SetDefaults()
        {
            Item.width = Item.height = 16;
            ExSD();
            Item.Lostbelt().CanDrawIcon = true;
        }
        public virtual void ExSD() { }

    }
}
