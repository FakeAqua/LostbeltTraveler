using System.Collections.Generic;
using System.IO;

namespace LostbeltTraveler.Core.NetCode
{
    public static class LostbeltNetcode
    {
        public static List<BaseLostbeltHandlePack> Handler = [];
        /// <summary>
        /// 发送时，第一个字段以他作为取包号。
        /// <br>如果没有正确的实例立刻返回0</br>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static int PackHandleType<T>() where T : BaseLostbeltHandlePack => GetInstance<T>()?.Type ?? 0;
        public static void HandleHJPacket(BinaryReader reader, int whoAmI)
        {
            //网络的收发包中，包头固定位int整形而非字节枚举。
            int index = reader.ReadInt32();
            //检查是否越界，并尝试丢出这个log
            if (index < 0 || index >= Handler.Count)
                throw new IOException($"LostbeltTraveler : Received invalid packet index {index} from player {whoAmI}");
            Handler[index].Read(reader, whoAmI);
        }
    }
}
