using System;
using System.Security.Cryptography;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal static class LakituDrops
    {
        private const int SwimMushroomInterval = 4;
        private const int SecondLakituThrow = 6;
        private const int BowserChanceIn = 100;
        private const float ThrowSpeed = 150f;
        private const float ThrowLift = -120f;

        private static readonly IEnemyType[] Enemies =
        {
            EnemyTypes.Spiny,
            EnemyTypes.Goomba,
            EnemyTypes.Koopa,
            EnemyTypes.HammerBro,
            EnemyTypes.BulletBill,
            EnemyTypes.CheepCheep,
            EnemyTypes.Blooper,
            EnemyTypes.PiranhaPlant
        };

        private static readonly ItemType[] Items =
        {
            ItemType.Mushroom,
            ItemType.FireFlowerMushroom,
            ItemType.FireFlower,
            ItemType.FloatingCoin,
            ItemType.Star,
            ItemType.OneUpMushroom,
            ItemType.GoombaMushroom,
            ItemType.DecoyCoin,
            ItemType.LifeLossMushroom,
            ItemType.SlowFireFlower
        };

        public static void Spawn(Lakitu lakitu, float direction, Action<IEnemy> addEnemy, Action<IItem> addItem)
        {
            Vector2 position = lakitu.Position;
            Vector2 velocity = new Vector2(direction * ThrowSpeed, ThrowLift);

            if (lakitu.ThrowCount % SwimMushroomInterval == 0)
            {
                addItem(CreateThrownItem(ItemType.SwimMushroom, position, velocity));
                return;
            }

            if (lakitu.ThrowCount == SecondLakituThrow && !lakitu.HasPartner)
            {
                addEnemy(lakitu.CreatePartner(direction));
                return;
            }

            if (RandomNumberGenerator.GetInt32(BowserChanceIn) == 0)
            {
                IEnemy bowser = new Bowser(EnemyFactory.CreateEnemySprite(), position, isLevelBoss: false);
                bowser.Velocity = velocity;
                addEnemy(bowser);
                return;
            }

            int choice = RandomNumberGenerator.GetInt32(Enemies.Length + Items.Length);
            if (choice < Enemies.Length)
            {
                addEnemy(CreateThrownEnemy(Enemies[choice], position, direction));
            }
            else
            {
                addItem(CreateThrownItem(Items[choice - Enemies.Length], position, velocity));
            }
        }

        private static Item CreateThrownItem(ItemType type, Vector2 position, Vector2 velocity)
        {
            Item item = ItemFactory.Create(type, position);
            item.Throw(velocity);
            return item;
        }

        private static IEnemy CreateThrownEnemy(IEnemyType type, Vector2 position, float direction)
        {
            if (type == EnemyTypes.Spiny)
            {
                return EnemyFactory.CreateSpiny(position, direction * Spiny.ThrowSpeed);
            }
            if (type == EnemyTypes.BulletBill)
            {
                return EnemyFactory.CreateBulletBill(position, direction);
            }

            IEnemy enemy;
            if (type == EnemyTypes.Koopa)
            {
                enemy = EnemyFactory.CreateKoopa(position, canBeScared: false);
            }
            else if (type == EnemyTypes.PiranhaPlant)
            {
                enemy = new PiranhaPlant(EnemyFactory.CreateEnemyIdSprite(), position, isThrown: true);
            }
            else
            {
                enemy = EnemyFactory.Create(type, position);
            }

            float verticalSpeed = type == EnemyTypes.CheepCheep ? ThrowSpeed : ThrowLift;
            enemy.Velocity = new Vector2(direction * ThrowSpeed, verticalSpeed);
            return enemy;
        }
    }
}
