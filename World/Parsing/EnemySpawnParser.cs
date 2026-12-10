using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Enemies;
using static TeamUno.Mario.World.LevelLayerReader;
using static TeamUno.Mario.World.BlockTileIds;

namespace TeamUno.Mario.World
{
    /// <summary>
    /// Turns the enemies layer (plus cannon tiles found in the map layers) into enemy spawn definitions.
    /// </summary>
    internal static class EnemySpawnParser
    {
        internal const int CoinThiefKoopaId = 10006;

        internal static void AddEnemies(
            int[][] grid,
            int[][] background,
            List<EnemySpawnDefinition> enemies)
        {
            if (grid == null)
            {
                return;
            }

            for (int row = 0; row < grid.Length; row++)
            {
                for (int column = 0; column < grid[row].Length; column++)
                {
                    int tileId = grid[row][column];
                    IEnemyType enemyType = GetEnemyType(tileId);
                    if (enemyType == null || IsEnemyComponent(grid, tileId, column, row))
                    {
                        continue;
                    }

                    float xOffset = tileId == 39 || tileId == 44 ? TileSize / 2f
                        : tileId == 71 ? 16f : 0f;
                    float yOffset = enemyType is PiranhaPlantEnemyType
                        ? 2 * TileSize - PiranhaPlant.PiranhaHeight
                        : 0f;

                    enemies.Add(new EnemySpawnDefinition(
                        enemyType,
                        new Vector2(column * TileSize + xOffset, row * TileSize + yOffset),
                        tileId,
                        isUnderwater: tileId == 81 || GetLayerTile(background, column, row) == 186));
                }
            }
        }

        internal static void AddCannonSpawners(int[][] grid, List<EnemySpawnDefinition> enemies)
        {
            if (grid == null)
            {
                return;
            }

            for (int row = 0; row < grid.Length; row++)
            {
                for (int column = 0; column < grid[row].Length; column++)
                {
                    if (GetReferenceBlockId(grid[row][column]) == 63)
                    {
                        Vector2 position = new Vector2(column * TileSize, row * TileSize);
                        bool alreadyAdded = false;
                        foreach (EnemySpawnDefinition enemy in enemies)
                        {
                            if (enemy.Type is BulletBillCannonEnemyType && enemy.Position == position)
                            {
                                alreadyAdded = true;
                                break;
                            }
                        }

                        if (alreadyAdded)
                        {
                            continue;
                        }

                        enemies.Add(new EnemySpawnDefinition(
                            EnemyTypes.BulletBillCannon,
                            position,
                            grid[row][column]));
                    }
                }
            }
        }

        private static IEnemyType GetEnemyType(int tileId)
        {
            switch (tileId)
            {
                case CoinThiefKoopaId:
                    return EnemyTypes.CoinThiefKoopa;
                case 38:
                case 39:
                    return EnemyTypes.Koopa;
                case 70:
                case 71:
                    return EnemyTypes.Goomba;
                case 81:
                case 498:
                    return EnemyTypes.CheepCheep;
                case 40:
                    return EnemyTypes.Koopa;
                case 44:
                    return EnemyTypes.PiranhaPlant;
                case 48:
                    return EnemyTypes.Blooper;
                case 50:
                    return EnemyTypes.Lakitu;
                case 56:
                    return EnemyTypes.HammerBro;
                case 61:
                    return EnemyTypes.Bowser;
                case 90:
                    return EnemyTypes.BulletBill;
                default:
                    return null;
            }
        }

        private static bool IsEnemyComponent(int[][] grid, int tileId, int column, int row)
        {
            return tileId == 73 && row > 0 && grid[row - 1][column] == 38;
        }
    }
}
