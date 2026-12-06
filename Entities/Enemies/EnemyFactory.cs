using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Entities.Enemies
{
    internal static class EnemyFactory
    {
        private static Texture2D _enemyTexture;
        private static Texture2D _enemyIdTexture;
        private static Texture2D _tileSheetTexture;

        public static void Initialize(
            Texture2D enemyTexture,
            Texture2D tileSheetTexture,
            Texture2D enemyIdTexture)
        {
            ArgumentNullException.ThrowIfNull(enemyTexture);
            ArgumentNullException.ThrowIfNull(tileSheetTexture);
            ArgumentNullException.ThrowIfNull(enemyIdTexture);

            _enemyTexture = enemyTexture;
            _tileSheetTexture = tileSheetTexture;
            _enemyIdTexture = enemyIdTexture;
        }

        public static IEnemy Create(
            IEnemyType type,
            Vector2 position,
            int sourceSpriteTileId = -1)
        {
            ArgumentNullException.ThrowIfNull(type);
            return type.Create(position, sourceSpriteTileId);
        }

        public static IEnemy Create(
            ICheepCheepEnemyType type,
            Vector2 position,
            int sourceSpriteTileId,
            CheepCheepMovementMode movementMode)
        {
            ArgumentNullException.ThrowIfNull(type);
            return type.Create(position, sourceSpriteTileId, movementMode);
        }

        internal static Spiny CreateSpiny(Vector2 position, float horizontalVelocity)
        {
            ISprite sprite = CreateEnemyIdSprite();
            return new Spiny(sprite, position, horizontalVelocity);
        }

        internal static Koopa CreateKoopa(Vector2 position, bool canBeScared = true)
        {
            return new Koopa(
                CreateEnemySprite(),
                position,
                CreateKoopaShell,
                canBeScared: canBeScared);
        }

        internal static BulletBill CreateBulletBill(
            Vector2 position,
            float direction,
            int sourceTileId = BulletBill.DefaultTileId)
        {
            return new BulletBill(
                CreateEnemyIdSprite(),
                position,
                direction,
                sourceTileId);
        }

        internal static ISprite CreateEnemySprite()
        {
            return new SpriteSheetSprite(_enemyTexture, 3f, true);
        }

        internal static BulletBillCannon CreateBulletBillCannon(
            Vector2 position,
            int bulletBillTileId)
        {
            ArgumentNullException.ThrowIfNull(_enemyTexture);
            return new BulletBillCannon(
                new SpriteSheetSprite(_enemyTexture, 3f),
                position,
                bulletBillTileId);
        }

        internal static CheepCheep CreateCheepCheep(
            Vector2 position,
            int sourceTileId,
            CheepCheepMovementMode movementMode = CheepCheepMovementMode.Swimming)
        {
            return new CheepCheep(
                CreateEnemyIdSprite(),
                position,
                sourceTileId,
                movementMode);
        }

        internal static PiranhaPlant CreatePiranhaPlant(Vector2 position, int sourceTileId)
        {
            return new PiranhaPlant(
                CreateEnemyIdSprite(),
                position,
                sourceTileId);
        }

        internal static ISprite CreateEnemyIdSprite()
        {
            ArgumentNullException.ThrowIfNull(_enemyIdTexture);
            return new SpriteSheetSprite(_enemyIdTexture, 3f, useSpriteEffects: true);
        }

        internal static FireBarSegment CreateFireBarSegment(
            Vector2 rotationPoint,
            int segmentIndex,
            float startingAngle,
            string rotationDirection,
            bool isHazard)
        {
            ArgumentNullException.ThrowIfNull(_tileSheetTexture);
            ISprite sprite = new SpriteSheetSprite(_tileSheetTexture, 3f);
            return new FireBarSegment(
                sprite,
                rotationPoint,
                segmentIndex,
                startingAngle,
                rotationDirection,
                isHazard);
        }

        internal static KoopaShell CreateKoopaShell(Vector2 shellPos)
        {
            ISprite shellSprite = ProjectileSpriteFactory.Create(
        ProjectileType.KoopaShell, _enemyTexture, null);

            return new KoopaShell(shellSprite, shellPos, Vector2.Zero, isEnemyProjectile: false);
        }
    }
}
