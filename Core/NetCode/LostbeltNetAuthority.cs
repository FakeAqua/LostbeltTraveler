using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Core.NetCode
{
    public static class LostbeltNetAuthority
    {
        /// <summary>
        /// 检查玩家是否为本地玩家
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public static bool IsOwnerSide(this Player player)
        {
            if (Main.netMode == NetmodeID.Server)
                return false;
            return player != null && player.whoAmI == Main.myPlayer;
        }
        /// <summary>
        /// 检查射弹的归属人<see cref="Projectile.owner"/>是否为本地玩家<see cref="Main.myPlayer"/>
        /// </summary>
        /// <param name="proj"></param>
        /// <returns></returns>
        public static bool IsOwnerSide(this Projectile proj)
        {
            if (Main.netMode == NetmodeID.Server)
                return false;
            return proj.owner == Main.myPlayer;
        }
        /// <summary>
        /// 获取射弹的主人
        /// <br>这里附带了多人可用性的检查，用于检查owner是否无效 </br>
        /// </summary>
        /// <param name="proj"></param>
        /// <returns></returns>
        public static Player OwnerOrNull(this Projectile proj)
        {
            int slot = proj.owner;
            if (slot < 0 || slot >= Main.maxPlayers)
                return null;
            Player owner = Main.player[slot];
            return owner != null && owner.active ? owner : null;
        }
        /// <summary>
        /// 射弹主人是否仍然存活
        /// </summary>
        /// <param name="proj"></param>
        /// <returns></returns>
        public static bool OwnerAlive(this Projectile proj)
        {
            Player owner = proj.OwnerOrNull();
            return owner != null && !owner.dead;
        }
        /// <summary>
        /// 检查射弹是否仍然允许生成子射弹
        /// </summary>
        /// <param name="proj"></param>
        /// <returns></returns>
        public static bool CanSpawnChild(this Projectile proj) => proj.IsOwnerSide() && proj.OwnerAlive();
    }
}
