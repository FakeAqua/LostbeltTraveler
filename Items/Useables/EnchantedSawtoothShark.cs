using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.IDSets;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using LostbeltTraveler.Projs.Melee;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Useables
{
    internal class EnchantedSawtoothShark:LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Useables;
        public override void SetStaticDefaults()
        {
            //LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.Matter);
            ItemID.Sets.IsChainsaw[Type] = true;
            ScarletItemIDSets.IsHeldProjItem[Type] = true;
        }
        public override void ExSD()
        {
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.damage = 888;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = Item.useAnimation = 15;
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileType<EnchantedSwordfishHeldProj>();
            Item.tileBoost = 10;
            Item.axe = 21;
            Item.knockBack = .5f;
            Item.UseSound = SoundID.Item23;
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            EnchantedSwordfish.DrawPredrawTooltip(lines, ref x, ref y);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }

        public override bool CanUseItem(Player player)
        {
            return true;
        }
    }
}
