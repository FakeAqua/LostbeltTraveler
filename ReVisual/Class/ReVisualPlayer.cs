using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace LostbeltTraveler.ReVisual.Class
{
    public class ReVisualPlayer : ModPlayer
    {
        public bool reChlorophyteKnife = false;
        public bool reHellfire = false;
        public bool reCobaltKnife = false;
        public bool reOrihalcumKnife = false;
        public bool reAdamantiteKnife = false;
        public bool reMythrilKnife = false;
        public bool rePalladiumKnife = false;
        public bool reTitaniumKnife = false;
        public bool reBloodthirst = false;
        public bool reBackStabber = false;
        public bool reOreknife = false;
        public bool reLonginus = false;
        public bool reAccelerationism = false;
        public bool rePurplePuffer = false;
        public bool reCasta = false;
        public bool reSkeletronYoyo = false;
        public bool reRomanCandle = false;
        public bool reCrusadersCrossbow = false;
        public bool reKingBeeGun = false;
        public bool reBloodScepter = false;
        public bool reLiquidBow = false;
        public bool reTenNoon = false;
        public override void SaveData(TagCompound tag)
        {
            tag.Add("reChlorophyteKnife", reChlorophyteKnife);
            tag.Add("reHellfire", reHellfire);
            tag.Add("reCobaltKnife", reCobaltKnife);
            tag.Add("reOrihalcumKnife", reOrihalcumKnife);
            tag.Add("reAdamantiteKnife", reAdamantiteKnife);
            tag.Add("reMythrilKnife", reMythrilKnife);
            tag.Add("rePalladiumKnife", rePalladiumKnife);
            tag.Add("reTitaniumKnife", reTitaniumKnife);
            tag.Add("reBloodthirst", reBloodthirst);
            tag.Add("reBackStabber", reBackStabber);
            tag.Add("reOreknife", reOreknife);
            tag.Add("reLonginus", reLonginus);
            tag.Add("reAccelerationism", reAccelerationism);
            tag.Add("rePurplePuffer", rePurplePuffer);
            tag.Add("reCasta", reCasta);
            tag.Add("reSkeletronYoyo", reSkeletronYoyo);
            tag.Add("reRomanCandle", reRomanCandle);
            tag.Add("reCrusadersCrossbow", reCrusadersCrossbow);
            tag.Add("reKingBeeGun", reKingBeeGun);
            tag.Add("reBloodScepter", reBloodScepter);
            tag.Add("reLiquidBow", reLiquidBow);
            tag.Add("reTenNoon", reTenNoon);
        }
        public override void LoadData(TagCompound tag)
        {
            reChlorophyteKnife = tag.GetBool("reChlorophyteKnife");
            reHellfire = tag.GetBool("reHellfire");
            reCobaltKnife = tag.GetBool("reCobaltKnife");
            reOrihalcumKnife = tag.GetBool("reOrihalcumKnife");
            reAdamantiteKnife = tag.GetBool("reAdamantiteKnife");
            reMythrilKnife = tag.GetBool("reMythrilKnife");
            rePalladiumKnife = tag.GetBool("rePalladiumKnife");
            reTitaniumKnife = tag.GetBool("reTitaniumKnife");
            reBloodthirst = tag.GetBool("reBloodthirst");
            reBackStabber = tag.GetBool("reBackStabber");
            reOreknife = tag.GetBool("reOreknife");
            reLonginus = tag.GetBool("reLonginus");
            reAccelerationism = tag.GetBool("reAccelerationism");
            rePurplePuffer = tag.GetBool("rePurplePuffer");
            reCasta = tag.GetBool("reCasta");
            reSkeletronYoyo = tag.GetBool("reSkeletronYoyo");
            reRomanCandle = tag.GetBool("reRomanCandle");
            reCrusadersCrossbow = tag.GetBool("reCrusadersCrossbow");
            reKingBeeGun = tag.GetBool("reKingBeeGun");
            reBloodScepter = tag.GetBool("reBloodScepter");
            reLiquidBow = tag.GetBool("reLiquidBow");
            reTenNoon = tag.GetBool("reTenNoon");
        }
    }
}
