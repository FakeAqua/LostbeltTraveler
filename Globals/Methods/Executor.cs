using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Instances.Projs;
using LostbeltTraveler.Globals.Keybinds;
using LostbeltTraveler.Globals.Players;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Methods
{
    public static partial class LostbeltMethods
    {
        /// <summary>
        /// 增加处决计数。
        /// <br>这个方法会判断射弹已经命中(<see cref="LostbeltGlobalProjs.AddExecutionHit"/>为<see langword="true"/>)，因此只用于你不想立刻叠加处决进程时使用</br>
        /// <br>不然一般都会使用<see cref="AddExecutionTimeImmediate(Projectile, int, float)"/>和其重载方案<see cref="AddExecutionTimeImmediate{T}(Projectile, float)"/></br>
        /// </summary>
        /// <param name="proj">射弹</param>
        /// <param name="itemID">武器对应的物品ID</param>
        /// <param name="times">增加次数，默认为1</param>

        public static void AddExecutionTimeDelayed(this Projectile proj, int itemID, float times = 1)
        {
            if (!proj.Lostbelt().AddExecutionHit)
                return;
            proj.AddExecutionTimeDirectly(itemID, times);
        }
        /// <summary>
        /// 增加处决计数。
        /// <br>主要用于射弹命中时立刻叠加处决进程。最通用的方案</br>
        /// <br>不然一般都会使用<see cref="AddExecutionTimeImmediate(Projectile, int, float)"/>和其重载方案<see cref="AddExecutionTimeImmediate{T}(Projectile, float)"/></br>
        /// </summary>
        /// <param name="proj">射弹</param>
        /// <param name="itemID">武器对应的物品ID</param>
        /// <param name="times">增加次数，默认为1</param>

        public static void AddExecutionTimeImmediate(this Projectile proj, int itemID, float times = 1)
        {
            if (!proj.Lostbelt().HasExecutionMechanic)
                return;
            if (proj.Lostbelt().AddExecutionHit)
                return;
            proj.AddExecutionTimeDirectly(itemID, times);
        }
        /// <summary>
        /// 增加处决计数。
        /// <br>主要用于射弹命中时立刻叠加处决进程。最通用的方案</br>
        /// <br>不然一般都会使用<see cref="AddExecutionTimeImmediate(Projectile, int, float)"/>和其重载方案<see cref="AddExecutionTimeImmediate{T}(Projectile, float)"/></br>
        /// </summary>
        /// <param name="proj">射弹</param>
        /// <param name="times">增加次数，默认为1</param>
        /// <typeparam name="T">物品的类型名</typeparam>

        public static void AddExecutionTimeImmediate<T>(this Projectile proj, float times = 1) where T : ModItem => AddExecutionTimeImmediate(proj, ItemType<T>(), times);
        /// <summary>
        /// 直接增加当前物品处决进程的方案，用于射弹
        /// </summary>
        /// <param name="proj"></param>
        /// <param name="itemID"></param>
        /// <param name="times"></param>
        public static void AddExecutionTimeDirectly(this Projectile proj, int itemID, float times = 1)
        {
            Player owner = Main.player[proj.owner];
            AddExecutionTimeDirectly(owner, itemID, times);
        }
        /// <summary>
        /// 直接增加当前物品处决进程的方案
        /// </summary>
        /// <param name="owner">玩家</param>
        /// <param name="itemID">物品的类型名</param>
        /// <param name="times">增加次数，默认为1</param>

        public static void AddExecutionTimeDirectly(this Player owner, int itemID, float times = 1)
        {
            if (owner.Lostbelt().ExecutionListStored.ContainsKey(itemID))
            {
                owner.Lostbelt().ExecutionListStored[itemID] += times * (owner.Lostbelt().ExecutionSpeed);
                if (owner.Lostbelt().ExecutionListStored[itemID] > LostbeltList.ExecuteRequests[itemID])
                    owner.Lostbelt().ExecutionListStored[itemID] = LostbeltList.ExecuteRequests[itemID];
            }
        }
        /// <summary>
        /// 用于判断玩家是否允许发起处决
        /// <br>方法内直接硬编码了查看手动处决与自动处决的管理方案</br>
        /// </summary>
        /// <param name="owner">玩家</param>
        /// <param name="itemID">代行者的武器ID</param>
        /// <returns>
        /// <c>true</c>满足处决条件；<c>false</c>则反之。
        /// </returns>
        /// <remarks>
        /// <para>备注I：处决条件包括</para>
        /// <list type="bullet">
        /// <item><description>玩家手持的武器必须属于<see cref="ExecutorDamageClass"/>伤害类型</description></item>
        /// <item><description>根据武器ID从 <see cref="LostbeltList.ExecuteRequests"/>获取所需的处决要求</description></item>
        /// <item><description>在<see cref="LostbeltPlayer.ExecutionListStored"/>字典中存在，在其值>=上面获取的处决要求时则满足条件。</description></item>
        /// </list>
        /// <para>备注II：处决模式</para>
        /// <list type="bullet">
        /// <item><description>手动处决在<see cref="LostbeltPlayer.tacticalExecution"/>或<see cref="LostbeltPlayer.tacticalExecutionManual"/>为<see langword="true"/>，同时<see cref="LostbeltPlayer.tacticalExecutionInputCache"/> >0时进入判断</description></item>
        /// <item><description><see cref="LostbeltPlayer.tacticalExecutionInputCache"/>在经过这个方法后<b>不会立刻重置为0</b>，需要在调用这个方法之后手动重置</description></item>
        /// </list>
        /// </remarks>

        public static bool CheckExecution(this Player owner, int itemID)
        {
            owner.Lostbelt().ExecutionListStored.TryAdd(itemID, 0);
            LostbeltPlayer usPlayer = owner.Lostbelt();
            //检查玩家手持的武器
            Item item = owner.HeldItem;
            bool hasReforged = ModLoader.HasMod("ExpandedReforge");
            if (!item.DamageType.CountsAsClass<ExecutorDamageClass>() && !hasReforged)
                return false;
            if (!LostbeltList.ExecuteRequests.TryGetValue(itemID, out float executionTime))
                return false;
            if (usPlayer.tacticalExecution)
            {
                if (usPlayer.tacticalExecutionInputCache == 0)
                    return false;
                if (LostbeltKeybinds.GeneralActionKeybind.JustPressed)
                    return false;
                //无论啥情况，这里都要直接设置为否
                if (usPlayer.ExecutionListStored.TryGetValue(itemID, out float value))
                {
                    bool canExe = value >= executionTime;
                    return canExe;
                }
                else
                    return false;
            }
            else
            {
                if (usPlayer.ExecutionListStored.TryGetValue(itemID, out float value))
                {
                    return value >= executionTime;
                }
                else
                {
                    return false;
                }
            }
        }
        /// <summary>
        /// 查看玩家本身是否允许处决
        /// </summary>
        /// <param name="player">玩家</param>
        /// <returns></returns>
        public static bool GetExecutionSrike(this Player player)
        {
            return (player.Lostbelt().CanExecutionStrike);
        }
        /// <summary>
        /// 这东西干啥的？
        /// </summary>
        /// <param name="player"></param>
        /// <param name="itemType"></param>
        /// <returns></returns>
        public static bool CheckCurWeaponExecution(this Player player, int itemType)
        {
            if (!LostbeltList.ExecuteRequests.TryGetValue(itemType, out float value))
                return false;
            if (player.Lostbelt().ExecutionListStored.TryGetValue(itemType, out float value2))
            {
                return value == value2;
            }
            else
                return false;
        }

        /// <summary>
        /// 用于移除玩家指定武器ID的处决进程
        /// <br>这里的操作会直接将<see cref="LostbeltPlayer.ExecutionListStored"/>的键<see langword="Key"/>(即<paramref name="itemType"/>)对应的值<see langword="Value"/>设置为0</br>
        /// </summary>
        /// <param name="player">玩家</param>
        /// <param name="itemType">武器的物品ID</param>
        public static void RemoveExecutionProgress(this Player player, int itemType)
        {
            if (player.Lostbelt().ExecutionListStored.ContainsKey(itemType))
                player.Lostbelt().ExecutionListStored[itemType] = 0;
        }
        /// <summary>
        /// 用于移除玩家指定武器ID的处决进程，这是一个重载方法
        /// <br>这里的操作会直接将<see cref="LostbeltPlayer.ExecutionListStored"/>的键<see langword="Key"/>(即<see cref="Player.HeldItem"/>的type)对应的值<see langword="Value"/>设置为0</br>
        /// </summary>
        /// <param name="player">玩家</param>

        public static void RemoveExecutionProgress(this Player player)
        {
            if (player.Lostbelt().ExecutionListStored.ContainsKey(player.HeldItem.type))
                player.Lostbelt().ExecutionListStored[player.HeldItem.type] = 0;

        }
        /// <summary>
        /// 获取该代行者武器的武器类型
        /// <br>若<see cref="LostbeltList.ExecutorTypes"/>中不存在<paramref name="item"/>，则返回<see langword="false"/>以表不存在该值</br>
        /// </summary>
        public static bool GetExecuteTypes(this Item item, out ExecutorWeaponType type)
        {
            if (LostbeltList.ExecutorTypes.TryGetValue(item.type, out type))
                return true;
            else
                return false;
        }
        /// <summary>
        /// 比对当前武器是否为你需要的类型
        /// <br>若<see cref="LostbeltList.ExecutorTypes"/>中不存在<paramref name="item"/>，则返回<see langword="false"/>以表不存在该值</br>
        /// </summary>
        public static bool CheckExecuteTypes(this Item item, ExecutorWeaponType tpye)
        {
            if (LostbeltList.ExecutorTypes.TryGetValue(item.type, out ExecutorWeaponType executorWeaponType))
                return tpye == executorWeaponType;
            else
                return false;
        }
        /// <summary>
        /// 比对当前武器是否为你需要的类型
        /// <br>若<see cref="LostbeltList.ExecutorTypes"/>中不存在<paramref name="item"/>，则返回<see langword="false"/>以表不存在该值</br>
        /// </summary>
        public static bool CheckExecuteTypes(this int item, ExecutorWeaponType tpye)
        {
            if (LostbeltList.ExecutorTypes.TryGetValue(item, out ExecutorWeaponType executorWeaponType))
                return tpye == executorWeaponType;
            else
                return false;
        }


        /// <summary>
        /// 直接获取玩家手持的代行者武器的处决进程
        /// </summary>
        public static float GetExecuteProgress(this Player player) => GetExecuteProgress(player, player.HeldItem);
        /// <summary>
        /// 获取当前代行者武器的处决进程，返回-1为没有这个值，需谨慎使用
        /// </summary>
        public static float GetExecuteProgress(this Player player, Item item)
        {
            if (!item.IsLegal())
                return -1;
            if (!item.DamageType.CountsAsClass<ExecutorDamageClass>())
                return -1;
            if (!LostbeltList.ExecuteRequests.ContainsKey(item.type))
                return -1;
            return player.Lostbelt().ExecutionListStored[item.type];
        }
        /// <summary>
        /// 查看射弹是否允许处决
        /// </summary>
        /// <param name="projectile"></param>
        /// <returns></returns>
        public static bool CheckExecution(this Projectile projectile)
        {
            Player player = Main.player[projectile.owner];
            return player.GetExecutionSrike() && !projectile.Lostbelt().ExecutionStrike;
        }
    }
}
