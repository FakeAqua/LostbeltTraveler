using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace LostbeltTraveler.NPCs.Enemy.CelestialPillar
{
	public class ExecutorCelestialTower : ModNPC
	{
		public override string Texture => AssetsMatcher.NPCs.Enemy +Name;
		public const float AreaRadius = 4000f;
		public static Color EnergyColor => Color.Red;
		private int shieldRemaining;
		private int shieldMaximum;
		public int ShieldRemaining => Math.Max(0, shieldRemaining);
		public int ShieldMaximum => Math.Max(0, shieldMaximum);
		public bool IsDying => NPC.ai[2] == 1;
		public enum AttackStyle
		{
			None,
			ChasingSlasher
		}
		public ref float Timer => ref NPC.ai[0];
		public override void SetStaticDefaults()
		{
			NPCID.Sets.TrailingMode[Type] = 3;
			NPCID.Sets.TrailCacheLength[Type] = 4;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.LunarTowerVortex];
			NPCID.Sets.NPCBestiaryDrawModifiers draw = new() { PortraitScale = 0.55f, Scale = 0.55f };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, draw);
		}
		public override void SetDefaults()
		{
			NPC.CloneDefaults(NPCID.LunarTowerVortex);
			NPC.aiStyle = -1;
			NPC.dontTakeDamage = true;
			NPC.netAlways = true;
			//NPC.BossBar = GetInstance<ExamplePillarBossBar>();
			shieldMaximum = NPC.ShieldStrengthTowerMax;
			shieldRemaining = shieldMaximum;
		}
		public void RestoreEventState(int life, int shield, int maximum)
		{
			shieldMaximum = Math.Max(1, maximum);
			shieldRemaining = Math.Clamp(shield, 0, shieldMaximum);
			NPC.life = Math.Clamp(life, 1, NPC.lifeMax);
			NPC.dontTakeDamage = shieldRemaining > 0;
			NPC.netUpdate = true;
		}
		public override void SendExtraAI(BinaryWriter writer)
		{
			writer.Write(shieldRemaining);
			writer.Write(shieldMaximum);
		}

		public override void ReceiveExtraAI(BinaryReader reader)
		{
			shieldRemaining = reader.ReadInt32();
			shieldMaximum = reader.ReadInt32();
		}
		public ref float SoundTimer => ref NPC.ai[3];
		public ref float RefreshHealthTimer => ref NPC.localAI[0];
		public ref float UpdateTimer => ref NPC.ai[0];
		public override void AI()
		{
			if (IsDying)
			{
				DeathAnimation();
				return;
			}

			bool shielded = ShieldRemaining != 0;
			if (SoundTimer > 0f)
			{
				if (shielded != NPC.dontTakeDamage)
					SoundEngine.PlaySound(SoundID.NPCDeath58, NPC.position);
				else if (SoundTimer == 1f)
					SoundEngine.PlaySound(SoundID.NPCDeath3, NPC.position);
				SoundTimer++;
				if (SoundTimer > 120f)
					SoundTimer = 0f;
			}
			NPC.dontTakeDamage = shielded;
			NPC.TargetClosest(faceTarget: false);
			Player player = Main.player[NPC.target];
			if (player.Distance(NPC.Center) > 2000f)
				RefreshHealthTimer++;
			if (RefreshHealthTimer >= 60f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				RefreshHealthTimer = 0f;
				NPC.netUpdate = true;
				NPC.life = (int)Clamp(NPC.life + 200, 0f, NPC.lifeMax);
			}
			else
			{
				RefreshHealthTimer = 0;
			}
			HoverAboveGround();
			UpdateTimer++;
			if (UpdateTimer >= 300f)
			{
				UpdateTimer = 0f;
				NPC.netUpdate = true;
			}

			if (!Main.dedServ)
				AmbientDust();
			if (NPC.ai[1] > 0f)
				NPC.ai[1]--;
			if (Main.netMode != NetmodeID.MultiplayerClient)
				SpawnVortexPortals(player);
		}
		private void HoverAboveGround()
		{
			NPC.velocity = new Vector2(0f, (float)Math.Sin(TwoPi * UpdateTimer / 300f) * 0.5f);
			Point origin = NPC.Bottom.ToTileCoordinates();
			const int margin = 60;
			if (WorldGen.InWorld(origin.X, origin.Y, margin))
			{
				if (WorldUtils.Find(origin, Searches.Chain(new Searches.Down(10), new Terraria.WorldBuilding.Conditions.IsSolid()), out Point ground))
				{
					float amount = 1f - Math.Abs(origin.Y - ground.Y) / 10f;
					NPC.position.Y -= 1.5f * amount;
				}
				else if (!WorldUtils.Find(origin, Searches.Chain(new Searches.Down(20), new Terraria.WorldBuilding.Conditions.IsSolid()), out ground))
				{
					float amount = 1f;
					if (WorldUtils.Find(origin, Searches.Chain(new Searches.Down(30), new Terraria.WorldBuilding.Conditions.IsSolid()), out ground))
						amount = Utils.GetLerpValue(20f, 30f, Math.Abs(origin.Y - ground.Y), clamped: true);
					NPC.position.Y += 1.5f * amount;
				}
			}

			int worldWidth = Main.maxTilesX * 16;
			int worldHeight = Main.maxTilesX * 16;
			const int edge = margin * 16;
			if (NPC.Center.X < edge)
			{
				NPC.Center = new Vector2(edge + 80, NPC.Center.Y);
				NPC.netUpdate = true;
			}
			if (NPC.Center.X > worldWidth - edge)
			{
				NPC.Center = new Vector2(worldWidth - edge - 80, NPC.Center.Y);
				NPC.netUpdate = true;
			}
			if (NPC.Center.Y < edge)
			{
				NPC.Center = new Vector2(NPC.Center.X, edge + 80);
				NPC.netUpdate = true;
			}
			if (NPC.Center.Y > worldHeight - edge)
			{
				NPC.Center = new Vector2(NPC.Center.X, worldHeight - edge - 80);
				NPC.netUpdate = true;
			}
			//if (!Main.isThereAWorldSurface)
			//{
			//	if (NPC.position.Y < 640f)
			//	{
			//		NPC.position.Y = (float)Main.rockLayer * 16f;
			//		NPC.netUpdate = true;
			//	}
			//}
			else if (!Main.remixWorld && !Main.getGoodWorld && NPC.Bottom.Y > Main.worldSurface * 16.0 - 100.0)
			{
				NPC.position.Y = (float)Main.worldSurface * 16f - NPC.height - 100f;
			}
		}
		private void AmbientDust()
		{
			if (Main.rand.Next(5) == 0)
			{
				Dust dust = Main.dust[Dust.NewDust(NPC.Left, NPC.width, NPC.height / 2, DustID.MarblePot)];
				dust.position = NPC.Center + Vector2.UnitY.RotatedByRandom(2.094395160675049) * new Vector2(NPC.width / 2, NPC.height / 2) * (0.8f + Main.rand.NextFloat() * 0.2f);
				dust.velocity.X = 0f;
				dust.velocity.Y = Math.Abs(dust.velocity.Y) * 0.25f;
			}
			for (int i = 0; i < 3; i++)
			{
				if (Main.rand.Next(5) != 0)
					continue;
				Dust dust = Main.dust[Dust.NewDust(NPC.Top + new Vector2(-NPC.width * (0.33f - 0.11f * i), -20f), (int)(NPC.width * (0.66f - 0.22f * i)), 20, DustID.Vortex)];
				dust.velocity.X = 0f;
				dust.velocity.Y = -Math.Abs(dust.velocity.Y - i + NPC.velocity.Y - 4f);
				dust.noGravity = true;
				dust.fadeIn = 1f;
				dust.color = Color.Black;
				dust.scale = 1f + Main.rand.NextFloat() + i * 0.3f;
			}
		}

		private void SpawnVortexPortals(Player player)
		{
			if (NPC.ai[1] <= 0f && player.active && !player.dead && NPC.Distance(player.Center) < 3240f && !Collision.CanHitLine(NPC.Center, 0, 0, player.Center, 0, 0))
			{
				NPC.ai[1] = 60 + Main.rand.Next(120);
				Point point = player.Top.ToTileCoordinates();
				bool spawnMinions = CountMinions() < 12;
				for (int i = 0; i < 10; i++)
				{
					if (WorldGen.SolidTile(point.X, point.Y) || point.Y <= 10)
						break;
					point.Y--;
				}
				//Projectile.NewProjectile(NPC.GetSource_FromAI(), point.X * 16 + 8, point.Y * 16 + (spawnMinions ? 24 : 17),
				//	0f, 0f, spawnMinions ? ModContent.ProjectileType<ExamplePortal>() : 578,
				//	0, spawnMinions ? 0f : 1f, Main.myPlayer, ai2: NPC.whoAmI + 1);
				NPC.netUpdate = true;
			}
			if (NPC.ai[1] > 0f || !player.active || player.dead || NPC.Distance(player.Center) >= 1080f || player.position.Y - NPC.position.Y >= 400f || CountMinions() >= 12)
				return;
			NPC.ai[1] = 420 + Main.rand.Next(360);
			NPC.netUpdate = true;
			Point tower = NPC.Center.ToTileCoordinates();
			Point target = player.Center.ToTileCoordinates();
			if ((player.Center - NPC.Center).Length() > 2000f)
				return;
			for (int attempt = 0; attempt < 100; attempt++)
			{
				int x = Main.rand.Next(target.X - 20, target.X + 21);
				int y = Main.rand.Next(target.Y - 20, target.Y + 21);
				if (!WorldGen.InWorld(x, y, 2))
					continue;
				if (!(y < target.Y - 8 || y > target.Y + 8 || x < target.X - 8 || x > target.X + 8) || !(y < tower.Y - 3 || y > tower.Y + 3 || x < tower.X - 3 || x > tower.X + 3) || Main.tile[x, y].HasUnactuatedTile)
					continue;
				if (Main.tile[x, y].LiquidType == LiquidID.Lava || Collision.SolidTiles(x - 2, x + 2, y - 2, y + 2) || !Collision.CanHitLine(NPC.Center, 0, 0, player.Center, 0, 0))
					continue;
				//Projectile.NewProjectile(NPC.GetSource_FromAI(), x * 16 + 8, y * 16 + 8, 0f, 0f,
				//	ModContent.ProjectileType<ExamplePortal>(), 0, 0f, Main.myPlayer, ai2: NPC.whoAmI + 1);
				break;
			}
		}
		private int CountMinions()
		{
			int count = 0;
			//foreach (NPC npc in Main.ActiveNPCs)
			//	if (npc.ModNPC is ExampleEnemy or ExampleRangedEnemy && (int)npc.ai[0] == NPC.whoAmI + 1)
			//		count++;
			return count;
		}

		public void RegisterGuardKill(Vector2 position)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || IsDying || ShieldRemaining <= 0)
				return;
			//Projectile.NewProjectile(NPC.GetSource_FromAI(), position, Vector2.Zero,
			//	ModContent.ProjectileType<ExampleSoul>(), 0, 0f, Main.myPlayer, NPC.whoAmI + 1);
		}

		public void ReceiveSoul()
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || IsDying || ShieldRemaining <= 0)
				return;
			shieldRemaining--;
			NPC.ai[3] = 1f;
			NPC.netUpdate = true;
		}

		public override bool CheckDead()
		{
			if (IsDying && NPC.ai[1] >= 180f)
				return true;
			if (!IsDying)
			{
				NPC.ai[2] = 1f;
				NPC.ai[1] = 0f;
				//NPC.PrepareForDeathAnimation();
			}
			return false;
		}

		private void DeathAnimation()
		{
			NPC.velocity = Vector2.UnitY * NPC.velocity.Length();
			if (NPC.velocity.Y < 0.25f)
				NPC.velocity.Y += 0.02f;
			if (NPC.velocity.Y > 0.25f)
				NPC.velocity.Y -= 0.02f;
			NPC.dontTakeDamage = true;
			NPC.ai[1]++;
			if (NPC.ai[1] > 120f)
				NPC.Opacity = 1f - (NPC.ai[1] - 120f) / 60f;
			if (!Main.dedServ)
				DeathDustAndSound();
			if (NPC.ai[1] >= 180f)
			{
				NPC.life = 0;
				NPC.HitEffect(0, 1337.0);
				NPC.checkDead();
			}
		}

		private void DeathDustAndSound()
		{
			const int dustType = 229;
			if (Main.rand.NextBool(5) && NPC.ai[1] < 120f)
			{
				for (int i = 0; i < 3; i++)
				{
					Dust dust = Main.dust[Dust.NewDust(NPC.Left, NPC.width, NPC.height / 2, dustType)];
					dust.position = NPC.Center + Vector2.UnitY.RotatedByRandom(4.188790321350098) * new Vector2(NPC.width * 1.5f, NPC.height * 1.1f) * 0.8f * (0.8f + Main.rand.NextFloat() * 0.2f);
					dust.velocity.X = 0f;
					dust.velocity.Y = -Math.Abs(dust.velocity.Y - i + NPC.velocity.Y - 4f) * 3f;
					dust.noGravity = true;
					dust.fadeIn = 1f;
					dust.scale = 1f + Main.rand.NextFloat() + i * 0.3f;
				}
			}
			if (NPC.ai[1] < 150f)
			{
				for (int i = 0; i < 3; i++)
				{
					if (Main.rand.NextBool(4))
						continue;
					Dust dust = Main.dust[Dust.NewDust(NPC.Top + new Vector2(-NPC.width * (0.33f - 0.11f * i), -20f), (int)(NPC.width * (0.66f - 0.22f * i)), 20, dustType)];
					dust.velocity.X = 0f;
					dust.velocity.Y = -Math.Abs(dust.velocity.Y - i + NPC.velocity.Y - 4f) * (1f + NPC.ai[1] / 180f * 0.5f);
					dust.noGravity = true;
					dust.fadeIn = 1f;
					dust.scale = 1f + Main.rand.NextFloat() + i * 0.3f;
				}
			}
			if (Main.rand.NextBool(5) && NPC.ai[1] < 150f)
			{
				for (int i = 0; i < 3; i++)
				{
					Vector2 position = NPC.Center + Vector2.UnitY.RotatedByRandom(4.188790321350098) * new Vector2(NPC.width, NPC.height) * 0.7f * Main.rand.NextFloat();
					float speed = 1f + Main.rand.NextFloat() * 2f + NPC.ai[1] / 180f * 4f;
					for (int j = 0; j < 6; j++)
					{
						Dust dust = Main.dust[Dust.NewDust(position, 4, 4, dustType)];
						dust.position = position;
						dust.velocity.X *= speed;
						dust.velocity.Y = -Math.Abs(dust.velocity.Y) * speed;
						dust.noGravity = true;
						dust.fadeIn = 1f;
						dust.scale = 1.5f + Main.rand.NextFloat() + j * 0.13f;
					}
					SoundEngine.PlaySound(Main.rand.NextBool(2) ? SoundID.NPCHit1 : SoundID.NPCHit18, position);
				}
			}
			if (Main.rand.NextBool(3) && NPC.ai[1] < 150f)
			{
				Dust dust = Main.dust[Dust.NewDust(NPC.Left, NPC.width, NPC.height / 2, DustID.MarblePot)];
				dust.position = NPC.Center + Vector2.UnitY.RotatedByRandom(4.188790321350098) * new Vector2(NPC.width / 2, NPC.height / 2) * (0.8f + Main.rand.NextFloat() * 0.2f);
				dust.velocity.X = 0f;
				dust.velocity.Y = Math.Abs(dust.velocity.Y) * 0.25f;
			}
			if (NPC.ai[1] % 60f == 1f)
				SoundEngine.PlaySound(SoundID.NPCDeath22, NPC.Center);
		}
		public override void FindFrame(int frameHeight)
		{
			NPC.frame.Y = 0;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			DropOneByOne.Parameters normal = new()
			{
				MinimumItemDropsCount = 12,
				MaximumItemDropsCount = 20,
				ChanceNumerator = 1,
				ChanceDenominator = 1,
				MinimumStackPerChunkBase = 1,
				MaximumStackPerChunkBase = 3,
				BonusMinDropsPerChunkPerPlayer = 0,
				BonusMaxDropsPerChunkPerPlayer = 0
			};
			DropOneByOne.Parameters expert = normal;
			expert.BonusMinDropsPerChunkPerPlayer = 1;
			expert.BonusMaxDropsPerChunkPerPlayer = 1;
			expert.MinimumStackPerChunkBase = (int)(normal.MinimumStackPerChunkBase * 1.5f);
			expert.MaximumStackPerChunkBase = (int)(normal.MaximumStackPerChunkBase * 1.5f);
			npcLoot.Add(new DropBasedOnExpertMode(new DropOneByOne(ItemID.FragmentVortex, normal), new DropOneByOne(ItemID.FragmentVortex, expert)));
		}

		public override void OnKill()
		{
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;
			//ExamplePillarWorldSystem.CompletePillar();
		}
	}
}
