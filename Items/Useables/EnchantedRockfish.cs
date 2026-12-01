using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using System.Collections.ObjectModel;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Useables
{
    internal class EnchantedRockfish : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Useables;
        public override void ExSD()
        {
            //重设定了。这个是真的会影响hitbox的
            Item.width = Item.height = 42;
            Item.DamageType = DamageClass.Melee;
            Item.damage = 1203;
            Item.useTime = Item.useAnimation = 30;
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4;
            Item.autoReuse = true;
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.hammer = 89;
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            EnchantedSwordfish.DrawPredrawTooltip(lines, ref x, ref y);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }

    }
}
