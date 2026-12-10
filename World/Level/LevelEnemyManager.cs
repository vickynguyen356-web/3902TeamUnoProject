using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class LevelEnemyManager
    {
        public static void Update(
            GameTime gameTime,
            LevelDefinition definition,
            LevelUpdateContext context,
            IReadOnlyList<IBlock> readOnlyBlocks,
            List<IEnemy> enemies,
            List<IItem> items,
            List<IProjectile> projectiles,
            Action<IEnemy> addEnemy)
        {
            Vector2 playerCenter = context.PlayerBounds.Center.ToVector2();
            for (int index = enemies.Count - 1; index >= 0; index--)
            {
                IEnemy enemy = enemies[index];
                Enemy movingEnemy = enemy as Enemy;

                if (enemy.IsDead)
                {
                    if (movingEnemy != null)
                    {
                        movingEnemy.UpdateDeathFall(gameTime);
                    }

                    if (movingEnemy == null
                        || LevelBounds.IsBelowLevel(enemy.Bounds, definition))
                    {
                        enemies.RemoveAt(index);
                        continue;
                    }
                }

                if (enemy is Bowser bowser)
                {
                    bowser.ListenerPosition = playerCenter;
                    bowser.LevelElapsedSeconds = context.LevelElapsedSeconds;
                }

                if (enemy is Blooper blooper)
                {
                    blooper.ListenerPosition = playerCenter;
                }

                Lakitu lakitu = enemy as Lakitu;
                if (lakitu != null)
                {
                    lakitu.ListenerPosition = playerCenter;
                    lakitu.FlagPosition = FindFlagPosition(readOnlyBlocks);
                    lakitu.LevelElapsedSeconds = context.LevelElapsedSeconds;
                }

                if (enemy is PiranhaPlant piranha)
                {
                    piranha.PlayerBounds = context.PlayerBounds;
                }

                if (enemy is BulletBill bulletBill)
                {
                    bulletBill.ListenerPosition = playerCenter;
                }

                if (enemy is Koopa koopa)
                {
                    koopa.ListenerPosition = playerCenter;
                    koopa.ListenerFacingDirection = context.PlayerFacing;
                }

                if (enemy is BulletBillCannon cannon)
                {
                    cannon.ListenerPosition = playerCenter;
                }

                enemy.Update(gameTime);

                if (movingEnemy != null)
                {
                    foreach (IEnemy spawnedEnemy in movingEnemy.EnemySpawns)
                    {
                        addEnemy(spawnedEnemy);
                    }

                    movingEnemy.ClearEnemySpawns();
                }

                // Collect before any removal check: a shy Koopa turns into a shell
                // and moves itself off-screen in the same frame.
                if (enemy is IProjectileEmitter emitter)
                {
                    foreach (IProjectile projectile in emitter.Projectiles)
                    {
                        projectiles.Add(projectile);
                    }

                    emitter.ClearProjectiles();
                }

                if (lakitu != null && lakitu.ShouldDespawn)
                {
                    enemies.RemoveAt(index);
                    continue;
                }

                if (movingEnemy != null)
                {
                    movingEnemy.UpdateGravity(gameTime);
                }

                if (enemy is CoinThiefKoopa thief)
                {
                    thief.TryStealCoin(items);
                }

                if (LevelBounds.IsBelowLevel(enemy.Bounds, definition))
                {
                    enemies.RemoveAt(index);
                    continue;
                }
            }

        }

        public static bool TryReviveShell(
            KoopaShell shell,
            IReadOnlyList<IBlock> blocks,
            Action<IEnemy> addEnemy)
        {
            float x = shell.Position.X
                + (KoopaShell.ShellWidth - Koopa.KoopaWidth) / 2f;
            float y = shell.Position.Y
                + KoopaShell.ShellHeight - Koopa.KoopaHeight;
            Rectangle spawnBounds = new Rectangle(
                (int)x,
                (int)y,
                Koopa.KoopaWidth,
                Koopa.KoopaHeight);

            foreach (IBlock block in blocks)
            {
                if (block.IsDeleted
                    || block.Type == BlockType.Empty
                    || block.Type == BlockType.Invisible
                    || block.Type == BlockType.Vine
                    || block.Type == BlockType.FlagPole
                    || block.Type == BlockType.Flag
                    || block.Type == BlockType.Platform)
                {
                    continue;
                }

                if (spawnBounds.Intersects(block.Bounds))
                {
                    return false;
                }
            }

            IEnemy newEnemy = EnemyFactory.Create(
                EnemyTypes.Koopa,
                new Vector2(x, y));
            addEnemy(newEnemy);
            shell.Kill();
            return true;
        }

        private static Vector2? FindFlagPosition(IReadOnlyList<IBlock> blocks)
        {
            foreach (IBlock block in blocks)
            {
                if (block.Type == BlockType.Flag)
                {
                    return new Vector2(
                        block.Bounds.Center.X,
                        block.Bounds.Center.Y);
                }
            }

            return null;
        }
    }
}
