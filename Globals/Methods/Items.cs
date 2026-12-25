using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Instances.Items;
using LostbeltTraveler.ReVisual.Class;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Methods
{
    public static partial class LostbeltMethods
    {
        public static void SetUpRarityPrice(this Item item, int rarityID)
        {
            item.rare = rarityID;
            item.value = LostbeltShopPrice.ConvertedToValue(rarityID);
        }
        public static void SetUpDamageItem(this Item item, int damage, float kb = 0.5f, int useTime = 30, int useAnimation = -1)
        {
            if (useAnimation == -1)
                item.useAnimation = useTime;
            else
                item.useAnimation = useAnimation;
            item.knockBack = kb;
            item.useTime = useTime;
            item.damage = damage;
        }
        public static void SetUpItemUseTime(this Item item, int useStyle, int itemUseTime, int? itemUseAnimation = null)
        {
            item.useStyle = useStyle;
            item.useTime = itemUseTime;
            item.useAnimation = itemUseAnimation ?? itemUseTime;
        }
        public static void SetUpItemShoot<T>(this Item item, float itemShootSpeed, float knocback = 3f) where T : ModProjectile
        {
            item.shoot = ProjectileType<T>();
            item.shootSpeed = itemShootSpeed;
            item.knockBack = knocback;
        }
        public static bool IsLegal(this Item item)
        {
            return !item.IsAir && item is not null;
        }
        public static bool IsTool(this Item item)
        {
            return item.IsLegal() && (item.pick > 0 || item.axe > 0 || item.hammer > 0);
        }
        public static bool IsWeapon(this Item item)
        {
            return (!item.IsTool() && (item.damage > 0 || item.type == ItemID.CoinGun) || (ScarletItemIDSets.CountAsWeapon[item.type]));
        }
        public static bool IsExecutorWeapon(this Item item)
        {
            if (!item.IsLegal())
                return false;
            return LostbeltList.ExecuteRequests.ContainsKey(item.type);
        }
        /// <summary>
        /// 让原版的手持也可以像手持弹幕一样旋转<br/>
        /// 随便找一个每帧调用的方法调用即可<br/>
        /// </summary>
        public static void NoHeldProjUpdateAim(this Player player, float rotationOffset = 0f, float rotationSpeed = 1f)
        {
            player.ChangeDir(Math.Sign((player.LocalMouseWorld() - player.Center).X));

            Vector2 aimVect = player.LocalMouseWorld() - player.Center;
            aimVect.SafeNormalize(Vector2.UnitX);

            float targetRotation = aimVect.ToRotation();

            if (player.LocalMouseWorld().X < player.Center.X)
                player.itemRotation = player.itemRotation.AngleLerp(targetRotation - ToRadians(rotationOffset) + Pi, rotationSpeed);
            else
                player.itemRotation = player.itemRotation.AngleLerp(targetRotation + ToRadians(rotationOffset), rotationSpeed);
        }
        public static void HoldoutProjUpdateAim(this Item item, Projectile proj, float recoilPower, Vector2? offset = null)
        {
            if (proj.ModProjectile is ReVisualRecoilProj holdout)
            {
                holdout.SetUpHoldoutData(item.type, recoilPower, item.useAnimation, offset ?? Vector2.Zero);
            }
        }
        public static void ApplyPrefixToThis(ref Item item, int prefixID, bool passOver = false)
        {
            if (item.CanApplyPrefix(prefixID))
            {
                item.ResetPrefix();
                item.Prefix(prefixID);

            }
        }
        public static bool IsBestPrefix(this Item item)
        {
            if (item.accessory)
            {
                return true;
            }
            if (item.damage > 0)
            {
                HashSet<int> isGoodPrefix = [PrefixID.Godly, PrefixID.Demonic, PrefixID.Legendary, PrefixID.Legendary2, PrefixID.Mythical, PrefixID.Unreal, PrefixType<Phantasmic>()];
                return isGoodPrefix.Contains(item.prefix) || item.Lostbelt().ItemBelongTo != Database.Enums.EnumItemOwner.None || item.consumable == true;
            }
            return true;
        }
        /// <summary>
        /// 根据你输入的总防御直接分配三套护甲的防御值
        /// <br>默认的计算方法为，将totalDefense/3后，再按照规律分配</br>
        /// <br>分配规律为，头部部件总会比胸甲部件少totalDefense/3*.6f的防御，而护腿部件比胸甲部件少TotalDefense/3*.3f的防御</br>
        /// <br>最后这几个相加起来，便是总的totalDefense防御力</br>
        /// <br>其返回至为你根据type的输入后分配给单个部件的护甲值，其中type = 0时为头盔，type = 1时为胸甲, type =2时为护腿</br>
        /// <br>这个方法在护甲部件防御值足够大（至少大于15点）的时候使用才比较合适，小防御不需要经过这个以避免一些大惊小怪的Bug</br>
        /// </summary>
        /// <param name="item"></param>
        /// <param name="totalDefense"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static int FastSetArmorDefense(this Item item, int totalDefense, int type = 0)
        {
            float baseValue = totalDefense / 3f;
            float chestFloat = baseValue * 1.3f;
            int chest = (int)Math.Round(chestFloat, MidpointRounding.AwayFromZero);
            int head = (int)Math.Round(chestFloat - baseValue * .6f, MidpointRounding.AwayFromZero);
            int legs = (int)Math.Round(chestFloat - baseValue * .3f, MidpointRounding.AwayFromZero);
            chest += totalDefense - (head + chest + legs);
            if (head < 0)
            {
                chest += head;
                head = 0;
            }
            if (legs < 0)
            {
                chest += legs;
                legs = 0;
            }
            return type switch
            {
                1 => chest,
                2 => legs,
                _ => head,
            };
        }
        public static int ScarletSpawnItem(IEntitySource source, Vector2 pos, Rectangle rec, int item, int stack = 1)
        {
            int number = Item.NewItem(source, (int)pos.X, (int)pos.Y, rec.Width, rec.Height, item, stack, noBroadcast: false, -1);

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, number, 1f);
            return number;
        }
    }
}
