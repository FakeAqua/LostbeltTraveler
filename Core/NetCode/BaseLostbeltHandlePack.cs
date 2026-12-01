using System.IO;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core.NetCode
{
    /// <summary>
    /// 基础联机数据包的抽象基类
    /// </summary>
    public abstract class BaseLostbeltHandlePack : ModType
    {
        public int Type;
        protected override void Register()
        {
            Type = LostbeltNetcode.Handler.Count;
            if (!LostbeltNetcode.Handler.Contains(this))
                LostbeltNetcode.Handler.Add(this);
        }
        public virtual void Read(BinaryReader reader, int whoAmI)
        {

        }
    }
}
