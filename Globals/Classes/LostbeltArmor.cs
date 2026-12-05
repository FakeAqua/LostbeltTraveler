using LostbeltTraveler.Globals.Handlers;
using Terraria;

namespace LostbeltTraveler.Globals.Classes
{
    public abstract class LostbeltArmorAlt : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Armors;
    }
    public abstract class LostbeltArmor : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Armors;
    }

}
