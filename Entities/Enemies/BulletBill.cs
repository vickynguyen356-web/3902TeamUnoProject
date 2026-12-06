using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal sealed class BulletBill : Enemy
    {
        public const int BulletBillWidth = 48;
        public const int BulletBillHeight = 48;
        private const float HorizontalSpeed = 180f;
        private const float HomingDelaySeconds = 0.3f;
        private const float HomingTurnRate = 2.6f;
        private const float HomingMaximumSpeed = 270f;
        private const float HomingAcceleration = 140f;
        public const int DefaultTileId = 90;

        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _animations;
        private float _homingElapsed;

        // Refreshed by LevelEnemyManager so the bill can curve toward Mario.
        public Vector2? ListenerPosition { get; set; }

        public override bool CollidesWithBlocks
        {
            get { return false; }
        }

        public override int Width
        {
            get { return BulletBillWidth; }
        }

        public override int Height
        {
            get { return BulletBillHeight; }
        }

        public override Rectangle CollisionBounds
        {
            get
            {
                return new Rectangle(
                    (int)Position.X + 4,
                    (int)Position.Y + 4,
                    BulletBillWidth - 8,
                    BulletBillHeight - 8);
            }
        }

        public BulletBill(
            ISprite sprite,
            Vector2 position,
            float direction,
            int sourceTileId = DefaultTileId)
            : base(sprite, position)
        {
            ArgumentOutOfRangeException.ThrowIfEqual(direction, 0f);

            Velocity = new Vector2(Math.Sign(direction) * HorizontalSpeed, 0f);
            SpriteFrame frame = EnemySpriteSheet.CreateEnemyIdFrame(sourceTileId, 16, 16);
            _animations = new Dictionary<EntityAnimationState, SpriteAnimation>
            {
                { EntityAnimationState.Idle, new SpriteAnimation(1f, frame) }
            };
            UpdateMovementAnimation(new GameTime(), _animations);
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = Math.Min(
                (float)gameTime.ElapsedGameTime.TotalSeconds, 1f / 30f);
            if (!IsDead)
            {
                _homingElapsed += elapsedSeconds;
                if (ListenerPosition.HasValue && _homingElapsed >= HomingDelaySeconds)
                {
                    UpdateHoming(elapsedSeconds);
                }

                Position += Velocity * elapsedSeconds;
            }

            UpdateMovementAnimation(gameTime, _animations);
        }

        private void UpdateHoming(float elapsedSeconds)
        {
            Vector2 center = new Vector2(Bounds.Center.X, Bounds.Center.Y);
            Vector2 toListener = ListenerPosition.Value - center;
            if (toListener.LengthSquared() < 1f)
            {
                return;
            }

            float currentAngle = (float)Math.Atan2(Velocity.Y, Velocity.X);
            float targetAngle = (float)Math.Atan2(toListener.Y, toListener.X);
            float difference = MathHelper.WrapAngle(targetAngle - currentAngle);
            float maximumTurn = HomingTurnRate * elapsedSeconds;
            float newAngle = currentAngle + Math.Clamp(difference, -maximumTurn, maximumTurn);
            float speed = Math.Min(
                HomingMaximumSpeed,
                Velocity.Length() + HomingAcceleration * elapsedSeconds);
            Velocity = new Vector2((float)Math.Cos(newAngle), (float)Math.Sin(newAngle)) * speed;
        }

        public override void UpdateGravity(GameTime gameTime)
        {
            if (IsDead)
            {
                base.UpdateGravity(gameTime);
            }
        }
    }
}
