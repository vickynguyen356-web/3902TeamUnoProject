using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal class Lakitu : Enemy
    {
        private const float MovementSpeed = 120f;
        private const float SideDistance = 96f;
        private const float ThrowIntervalSeconds = 3f;
        private const float MinimumThrowIntervalSeconds = 0.55f;
        private const float ThrowIntervalDecreasePerSecond = 0.02f;
        private const float CloudDurationSeconds = 0.75f;
        private const float CameraRange = 960f;
        private const float FlagRetreatDistance = 30f * 48f;
        private const float RetreatSpeed = 240f;
        private const float ThrownEnemySpeed = 150f;
        private const float ThrownEnemyLift = -120f;
        public const int LakituWidth = 48;
        public const int LakituHeight = 96;

        private readonly SpriteAnimation _lakituAnimation;
        private readonly SpriteAnimation _cloudAnimation;
        private readonly float _startingY;
        private float _sideChangeElapsed;
        private float _throwElapsed;
        private float _baseThrowIntervalSeconds = ThrowIntervalSeconds;
        private float _cloudElapsed;
        private bool _isInCloud;
        private bool _isRetreating;
        private FacingDirection _side = FacingDirection.Left;

        public Vector2? ListenerPosition { get; set; }
        public Vector2? FlagPosition { get; set; }
        public float LevelElapsedSeconds { get; set; }
        internal bool ShouldDespawn
        {
            get
            {
                return _isRetreating
                    && ListenerPosition.HasValue
                    && Position.X + Width < ListenerPosition.Value.X - CameraRange;
            }
        }

        public override int Width
        {
            get { return LakituWidth; }
        }

        public override int Height
        {
            get { return LakituHeight; }
        }

        public override bool CollidesWithBlocks
        {
            get
            {
                return false;
            }
        }

        public Lakitu(ISprite sprite, Vector2 position)
            : base(sprite, position)
        {
            _startingY = position.Y;
            _lakituAnimation = LakituSpriteFactory.CreateLakituAnimation();
            _cloudAnimation = LakituSpriteFactory.CreateCloudAnimation();
            Sprite.Update(new GameTime(), _lakituAnimation);
        }

        public void SetThrowInterval(float seconds)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seconds);
            _baseThrowIntervalSeconds = seconds;
        }

        private float CurrentThrowIntervalSeconds
        {
            get
            {
                return Math.Max(
                    MinimumThrowIntervalSeconds,
                    _baseThrowIntervalSeconds - LevelElapsedSeconds * ThrowIntervalDecreasePerSecond);
            }
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = Math.Min(
                (float)gameTime.ElapsedGameTime.TotalSeconds, 1f / 30f);
            if (IsDead)
            {
                Velocity = new Vector2(0f, Velocity.Y);
                Sprite.Update(gameTime, _lakituAnimation);
                return;
            }

            if (ListenerPosition.HasValue)
            {
                UpdatePosition(elapsedSeconds, ListenerPosition.Value);
                UpdateSpinyThrow(elapsedSeconds, ListenerPosition.Value);
            }

            StateMachine.Update(new Vector2(
                ListenerPosition.HasValue ? ListenerPosition.Value.X - Position.X : Velocity.X,
                0f));
            Sprite.Update(gameTime, _isInCloud ? _cloudAnimation : _lakituAnimation);
        }

        public override void UpdateGravity(GameTime gameTime)
        {
            if (IsDead)
            {
                base.UpdateGravity(gameTime);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Sprite.Draw(spriteBatch, Bounds, StateMachine.FacingDirection);
        }

        private void UpdatePosition(float elapsedSeconds, Vector2 listener)
        {
            if (!_isRetreating
                && FlagPosition.HasValue
                && FlagPosition.Value.X - listener.X <= FlagRetreatDistance)
            {
                _isRetreating = true;
                _isInCloud = false;
            }

            if (_isRetreating)
            {
                Velocity = new Vector2(-RetreatSpeed, 0f);
                Position = new Vector2(Position.X - RetreatSpeed * elapsedSeconds, _startingY);
                return;
            }

            _sideChangeElapsed += elapsedSeconds;
            if (_sideChangeElapsed >= 8f)
            {
                _sideChangeElapsed -= 8f;
                _side = _side == FacingDirection.Left
                    ? FacingDirection.Right
                    : FacingDirection.Left;
            }

            float desiredX = listener.X
                + (_side == FacingDirection.Right ? SideDistance : -SideDistance);
            float deltaX = desiredX - Position.X;
            float movement = Math.Min(Math.Abs(deltaX), MovementSpeed * elapsedSeconds);
            Velocity = new Vector2(Math.Sign(deltaX) * MovementSpeed, 0f);
            Position = new Vector2(
                Position.X + Math.Sign(deltaX) * movement,
                _startingY);
        }

        private void UpdateSpinyThrow(float elapsedSeconds, Vector2 listener)
        {
            if (_isRetreating)
            {
                return;
            }

            if (_isInCloud)
            {
                _cloudElapsed += elapsedSeconds;
                if (_cloudElapsed >= CloudDurationSeconds)
                {
                    float direction = -1f;
                    if (listener.X >= Bounds.Center.X)
                    {
                        direction = 1f;
                    }

                    ThrowEnemy(direction);
                    _isInCloud = false;
                }

                return;
            }

            if (Math.Abs(listener.X - Position.X) > CameraRange)
            {
                return;
            }

            _throwElapsed += elapsedSeconds;
            if (_throwElapsed >= CurrentThrowIntervalSeconds)
            {
                _throwElapsed = 0f;
                _cloudElapsed = 0f;
                _isInCloud = true;
            }
        }

        private void ThrowEnemy(float direction)
        {
            IEnemy thrown;
            switch (System.Security.Cryptography.RandomNumberGenerator.GetInt32(4))
            {
                case 1:
                    thrown = EnemyFactory.Create(EnemyTypes.Goomba, Position);
                    thrown.Velocity = new Vector2(direction * ThrownEnemySpeed, ThrownEnemyLift);
                    break;
                case 2:
                    thrown = EnemyFactory.CreateKoopa(Position, canBeScared: false);
                    thrown.Velocity = new Vector2(direction * ThrownEnemySpeed, ThrownEnemyLift);
                    break;
                case 3:
                    thrown = EnemyFactory.Create(EnemyTypes.HammerBro, Position);
                    thrown.Velocity = new Vector2(direction * ThrownEnemySpeed, ThrownEnemyLift);
                    break;
                default:
                    thrown = EnemyFactory.CreateSpiny(Position, direction * Spiny.ThrowSpeed);
                    break;
            }

            QueueEnemySpawn(thrown);
        }
    }
}
