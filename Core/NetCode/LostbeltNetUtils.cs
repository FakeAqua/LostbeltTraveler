using LostbeltTraveler.Core.NetCode.Content;
using LostbeltTraveler.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core.NetCode
{
    /// <summary>
    /// 发送端静态方法组，这里目前只给<see cref="LostbeltPlayer.UpdateNetPacket"/>用了
    /// </summary>
    public static partial class LostbeltNetUtils
    {
        /// <summary>
        /// /同步指针世界坐标
        /// </summary>
        /// <param name="player"></param>
        /// <param name="mouseWorld"></param>
        public static void SyncedMouseWorld(this Player player, Vector2 mouseWorld)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = LostbeltTraveler.Instance.GetPacket();
            packet.Write(LostbeltNetcode.PackHandleType<ReadSyncMouseWorld>());
            packet.Write((byte)player.whoAmI);
            packet.WriteVector2(mouseWorld);
            packet.Send();
        }
        /// <summary>
        /// 同步鼠标左键按住状态
        /// </summary>
        /// <param name="player"></param>
        /// <param name="mouseLeft"></param>
        public static void SyncedMouseLeft(this Player player, bool mouseLeft)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = LostbeltTraveler.Instance.GetPacket();
            packet.Write(LostbeltNetcode.PackHandleType<ReadSyncMouseLeft>());
            packet.Write((byte)player.whoAmI);
            packet.Write(mouseLeft);
            packet.Send();
        }
        /// <summary>
        /// 同步鼠标右键按住状态
        /// </summary>
        /// <param name="player"></param>
        /// <param name="mouseRight"></param>
        public static void SyncedMouseRight(this Player player, bool mouseRight)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = LostbeltTraveler.Instance.GetPacket();
            packet.Write(LostbeltNetcode.PackHandleType<ReadSyncMouseRight>());
            packet.Write((byte)player.whoAmI);
            packet.Write(mouseRight);
            packet.Send();
        }
        /// <summary>
        /// 同步武器技能键，但我们没有这个东西，喂喂喂
        /// </summary>
        /// <param name="player"></param>
        /// <param name="weaponSkill"></param>
        public static void SyncedWeaponSkill(this Player player, bool weaponSkill)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = LostbeltTraveler.Instance.GetPacket();
            packet.Write(LostbeltNetcode.PackHandleType<ReadWeaponSkill>());
            packet.Write((byte)player.whoAmI);
            packet.Write(weaponSkill);
            packet.Send();
        }
        /// <summary>
        /// 同步冷却时间
        /// </summary>
        /// <param name="player"></param>
        /// <param name="type"></param>
        /// <param name="timeLeft"></param>
        public static void SyncedCooldown(this Player player, int type, int timeLeft)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket mp = LostbeltTraveler.Instance.GetPacket();
                mp.Write(LostbeltNetcode.PackHandleType<ReadSyncCooldown>());
                mp.Write(player.whoAmI);
                mp.Write(type);
                mp.Write(timeLeft);
                mp.Send();
            }
        }
        /// <summary>
        /// 同步立刻处死的冷却时间
        /// </summary>
        /// <param name="player"></param>
        /// <param name="type"></param>
        /// <param name="complete"></param>
        public static void SyncedKillCooldown(this Player player, int type, bool complete)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket mp = LostbeltTraveler.Instance.GetPacket();
                mp.Write(LostbeltNetcode.PackHandleType<ReadSyncKillCooldown>());
                mp.Write(player.whoAmI);
                mp.Write(type);
                mp.Write(complete);
                mp.Send();
            }
        }
    }
}
