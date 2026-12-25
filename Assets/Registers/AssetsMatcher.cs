using Terraria.ModLoader;

namespace LostbeltTraveler.Assets.Registers
{
    public class AssetsMatcher : ModSystem
    {
        internal static string Path_Tiles = $"LostbeltTraveler/Assets/Texture/Tiles";
        internal static string Tiles(string name)
        {
            return Path_Tiles + "/" + name;
        }
        public static class NPCs
        {
            public static string Path_NPCs = $"LostbeltTraveler/Assets/Texture/NPCs";
            public static readonly string Enemy = $"{Path_NPCs}/{nameof(Enemy)}/";
            public static string Matcher(string name, string type)
            {
                return type + name;
            }
        }
        public static class Items
        {
            public static string Path_Items = $"LostbeltTraveler/Assets/Texture/Items";
            public static readonly string Armors = $"{Path_Items}/{nameof(Armors)}/";
            public static readonly string Equips = $"{Path_Items}/{nameof(Equips)}/";
            public static readonly string Materials = $"{Path_Items}/{nameof(Materials)}/";
            public static readonly string Useables = $"{Path_Items}/{nameof(Useables)}/";
            public static readonly string Weapons = $"{Path_Items}/{nameof(Weapons)}/";
            public static readonly string Vanity = $"{Path_Items}/{nameof(Vanity)}/";
            public static readonly string Tiles = $"{Path_Items}/{nameof(Tiles)}/";
            public static string Matcher(string name, string type)
            {
                return type + name;
            }
            public static string LocalizedHelper(string assetPath)
            {
                if (assetPath.Equals(Armors))
                    return "Items.Armor";
                if (assetPath.Equals(Equips))
                    return "Items.Accessories";
                if (assetPath.Equals(Materials))
                    return "Items.Material";
                if (assetPath.Equals(Useables))
                    return "Items.Useable";
                if (assetPath.Equals(Weapons))
                    return "Items." + nameof(Weapons);
                if (assetPath.Equals(Vanity))
                    return "Items." + nameof(Vanity);
                if (assetPath.Equals(Tiles))
                    return "Items." + nameof(Tiles);
                return string.Empty;
            }
        }
    }
}
