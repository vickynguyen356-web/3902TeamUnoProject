using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal interface IEnemyType
    {
        IEnemy Create(Vector2 position, int sourceSpriteTileId);
    }

    internal interface ICheepCheepEnemyType : IEnemyType
    {
        IEnemy Create(
            Vector2 position,
            int sourceSpriteTileId,
            CheepCheepMovementMode movementMode);
    }

    internal static class EnemyTypes
    {
        public static IEnemyType Goomba { get; } = new GoombaEnemyType();
        public static IEnemyType Koopa { get; } = new KoopaEnemyType();
        public static IEnemyType CoinThiefKoopa { get; } = new CoinThiefKoopaEnemyType();
        public static IEnemyType PiranhaPlant { get; } = new PiranhaPlantEnemyType();
        public static IEnemyType HammerBro { get; } = new HammerBroEnemyType();
        public static IEnemyType Bowser { get; } = new BowserEnemyType();
        public static IEnemyType Lakitu { get; } = new LakituEnemyType();
        public static IEnemyType Spiny { get; } = new SpinyEnemyType();
        public static IEnemyType Blooper { get; } = new BlooperEnemyType();
        public static ICheepCheepEnemyType CheepCheep { get; } = new CheepCheepEnemyType();
        public static IEnemyType BulletBill { get; } = new BulletBillEnemyType();
        public static IEnemyType BulletBillCannon { get; } = new BulletBillCannonEnemyType();
    }

    internal sealed class GoombaEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new Goomba(EnemyFactory.CreateEnemySprite(), position);
        }
    }

    internal sealed class KoopaEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return EnemyFactory.CreateKoopa(position);
        }
    }

    internal sealed class PiranhaPlantEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            int tileId = sourceSpriteTileId < 0
                ? PiranhaPlant.ReferenceTileId
                : sourceSpriteTileId;
            return EnemyFactory.CreatePiranhaPlant(position, tileId);
        }
    }

    internal sealed class HammerBroEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new HammerBro(EnemyFactory.CreateEnemySprite(), position);
        }
    }

    internal sealed class BowserEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new Bowser(EnemyFactory.CreateEnemySprite(), position);
        }
    }

    internal sealed class LakituEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new Lakitu(EnemyFactory.CreateEnemyIdSprite(), position);
        }
    }

    internal sealed class SpinyEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new Spiny(EnemyFactory.CreateEnemyIdSprite(), position, -90f);
        }
    }

    internal sealed class BlooperEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new Blooper(EnemyFactory.CreateEnemyIdSprite(), position);
        }
    }

    internal sealed class CheepCheepEnemyType : ICheepCheepEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return Create(position, sourceSpriteTileId, CheepCheepMovementMode.Swimming);
        }

        public IEnemy Create(
            Vector2 position,
            int sourceSpriteTileId,
            CheepCheepMovementMode movementMode)
        {
            int tileId = sourceSpriteTileId < 0
                ? CheepCheepSpriteFactory.GreenTileId
                : sourceSpriteTileId;
            return EnemyFactory.CreateCheepCheep(position, tileId, movementMode);
        }
    }

    internal sealed class BulletBillEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            int tileId = sourceSpriteTileId < 0
                ? BulletBill.DefaultTileId
                : sourceSpriteTileId;
            return EnemyFactory.CreateBulletBill(position, -1f, tileId);
        }
    }

    internal sealed class BulletBillCannonEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            int tileId = sourceSpriteTileId < 0
                ? BulletBill.DefaultTileId
                : sourceSpriteTileId;
            return EnemyFactory.CreateBulletBillCannon(position, tileId);
        }
    }
}
