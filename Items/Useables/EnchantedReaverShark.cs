using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Useables
{
    internal class EnchantedReaverShark:LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Useables;
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.pick = 195;
            Item.tileBoost += 3;
            Item.DamageType = DamageClass.Melee;
            Item.damage = 123;
            Item.knockBack = 1.2f;
            Item.useTime = Item.useAnimation = 15;
            Item.UseSound = SoundID.Item1;
            Item.useStyle = ItemUseStyleID.Swing;
        }
        public override void HoldItem(Player player)
        {
            player.AddBuff(BuffID.Mining, 2);
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            EnchantedSwordfish.DrawPredrawTooltip(lines, ref x, ref y);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            base.MeleeEffects(player, hitbox);
        }
    }
}
