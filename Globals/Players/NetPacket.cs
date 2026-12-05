using LostbeltTraveler.Core.NetCode;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        /// <summary>
        /// 上一帧的玩家准星世界坐标
        /// <br>用于只在变化时发包</br>
        /// </summary>
        internal Vector2 oldSyncedMouseWorld;
        /// <summary>
        /// 本机的玩家准星世界坐标
        /// </summary>
        public Vector2 SyncedMouseWorld;

        internal bool OldMouseLeft;
        public bool MouseLeft;

        internal bool OldMouseRight;
        public bool MouseRight;

        /// <summary>
        /// 目前没有用处
        /// </summary>
        public bool JustPressedWeaponSKill;
        public void UpdateNetPacket()
        {
            if (Main.myPlayer != Player.whoAmI)
                return;
            SyncedMouseWorld = Main.MouseWorld;
            MouseLeft = Main.mouseLeft;
            MouseRight = Main.mouseRight;
            if (SyncedMouseWorld != oldSyncedMouseWorld)
                Player.SyncedMouseWorld(Main.MouseWorld);
            if (MouseLeft != OldMouseLeft)
                Player.SyncedMouseLeft(Main.mouseLeft);
            if (MouseRight != OldMouseRight)
                Player.SyncedMouseRight(Main.mouseRight);
            OldMouseLeft = Main.mouseLeft;
            OldMouseRight = Main.mouseRight;
            oldSyncedMouseWorld = Main.MouseWorld;
        }

    }
}
