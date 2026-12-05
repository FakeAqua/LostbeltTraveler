using LostbeltTraveler.Globals.Keybinds;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Net;

namespace LostbeltTraveler.Core.NetCode
{
    /// <summary>
    /// 专门总控键位输入的联机问题的方法合集
    /// <br>用于服务器上的<see cref="ModKeybind"/>实际上是没有初始化的，如果直接去尝试获取<see cref="ModKeybind.Current"/>或者<see cref="ModKeybind.JustPressed"/>等状态，会丢出一个键值找不到的异常</br>
    /// <br>这个静态方法组编主要将这些东西封装起来，判断<see cref="Main.dedServ"/>并防止键位的实例为<see langword="null"/></br>
    /// </summary>
    public static class LostbeltNetInput
    {
        public static bool ActionJustPressed => !Main.dedServ && LostbeltKeybinds.GeneralActionKeybind is { } action && action.JustPressed;
        public static bool ActionJustReleased => !Main.dedServ && LostbeltKeybinds.GeneralActionKeybind is { } action && action.JustReleased;
        public static bool ActionCurrent => !Main.dedServ && LostbeltKeybinds.GeneralActionKeybind is { } action && action.Current;
        public static bool SkillJustPressed => !Main.dedServ && LostbeltKeybinds.GeneralSkillKeybind is { } skill && skill.JustPressed;
        public static bool ActionSkill => !Main.dedServ && LostbeltKeybinds.GeneralSkillKeybind is { } action && action.Current;
        public static bool ParryCurrent => !Main.dedServ && LostbeltKeybinds.ParryActionKeybind is { } parry && parry.Current;
        /// <summary>
        /// 获取玩家是否按住鼠标的世界坐标<see cref="Main.MouseWorld"/>
        /// <br>这里会经过服务器的判定，来判断是否采用<see cref="NetPacket"/>接收</br>
        /// <br>强烈建议所有鼠标世界坐标相关的逻辑都使用这个方法</br>
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>

        public static Vector2 LocalMouseWorld(this Player player)
        {
            if (player == null)
                return Vector2.Zero;
            if (player.whoAmI == Main.myPlayer && Main.netMode != NetmodeID.Server)
                return Main.MouseWorld;
            else
                return player.Lostbelt().SyncedMouseWorld;

        }

        /// <summary>
        /// 检查玩家是否按住鼠标左键<see cref="Main.mouseLeft"/>
        /// <br>这里会经过服务器的判定，来判断是否采用<see cref="NetPacket"/>接收</br>
        /// <br>强烈建议所有按住左键的逻辑都使用这个方法</br>
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public static bool JustPressLeftClick(this Player player)
        {
            if (player == null)
                return false;
            if (player.whoAmI == Main.myPlayer && Main.netMode != NetmodeID.Server)
                return Main.mouseLeft && !Main.mouseRight;
            else
                return player.Lostbelt().MouseLeft && !player.Lostbelt().MouseRight;
        }
        /// <summary>
        /// 检查玩家是否按住鼠标右键<see cref="Main.mouseRight"/>
        /// <br>这里会经过服务器的判定，来判断是否采用<see cref="NetPacket"/>接收</br>
        /// <br>强烈建议所有按住右键的逻辑都使用这个方法</br>
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>

        public static bool JustPressRightClick(this Player player)
        {
            if (player == null)
                return false;
            if (player.whoAmI == Main.myPlayer && Main.netMode != NetmodeID.Server)
                return !Main.mouseLeft && Main.mouseRight;
            else
                return !player.Lostbelt().MouseLeft && player.Lostbelt().MouseRight;

        }
    }
}
