using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Methods.SideTextPanel;
using LostbeltTraveler.Items.Useables;
using LostbeltTraveler.Projs.Melee;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class EnchantedSwordfish : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public static float MiningSpeed = .25f;
        public static int Defense = 8;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Type] = true;
            ItemID.Sets.Spears[Type] = true;
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.damage = 154;
            Item.SetUpNoUseGraphicItem(true);
            Item.UseSound = SoundID.Item1;
            Item.knockBack = .5f;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shootSpeed = 2.5f;
            Item.shoot = ProjectileType<EnchantedSwordfishHeldProj>();
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            DrawPredrawTooltip(lines, ref x, ref y);
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public static void DrawPredrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            //string description = GetInstance<TerraFlamethrowerBuff>().GetLocalizedValue("Description");
            string title = GetInstance<EnchantOrderBuff>().GetLocalizedValue("DisplayName");
            Mod Mod = LostbeltTraveler.Instance;
            List<SideTextPanelData> list =
                [
                new SideTextPanelData(new TooltipLine(Mod, "PanelTitle",title) {OverrideColor = Color.MidnightBlue},1,TextureAssets.Buff[ BuffType<EnchantOrderBuff>()].Value),
                ];
            string combine = "[i:EnchantedSword]" + $"[i:{Mod.Name}/{GetInstance<EnchantedSwordfish>().Name}]" + $"[i:{Mod.Name}/{nameof(EnchantedSawtoothShark)}]" + $"[i:{Mod.Name}/{nameof(EnchantedReaverShark)}]" + $"[i:{Mod.Name}/{nameof(EnchantedRockfish)}]";
            string detailText = GetInstance<EnchantedSwordfish>().GetLocalizationKey("BuffDescription").ToLangValue().ToFormatValue(combine, MiningSpeed.ToPercent(), "+" + Defense, "[i:EnchantedSword]");
            string[] textbundle = detailText.Split('\n');
            for (int i = 0; i < textbundle.Length; i++)
            {
                list.Add(new SideTextPanelData(new TooltipLine(Mod, "PanelDescription" + i, textbundle[i]), 1));
            }
            SideTextPanelMethods.DrawSideTextPanelWithTitleEdge(lines, list, x, y, Color.White, bgC: Color.MidnightBlue, edgeC: Color.White, useShinyBorder: true);


        }
        public override bool CanUseItem(Player player)
        {
            return !player.HasProj(Item.shoot);
        }
        public override bool? UseItem(Player player)
        {
            // Because we're skipping sound playback on use animation start, we have to play it ourselves whenever the item is actually used.
            if (!Main.dedServ && Item.UseSound.HasValue)
            {
                SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
            }
            return null;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Swordfish).
                AddIngredient(ItemID.FallenStar, 300).
                DisableDecraft().
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
