using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Projectiles
{
    internal class KoopaShell : Projectile
    {
        private const float MoveSpeed = 520f;
        private const float BowlingSlideDistance = 1344f;
        private const float Gravity = 1500f;
        private const float MaximumFallSpeed = 700f;
        private const float KickGraceDurationSeconds = 0.4f;
        private const float KnockOffHop = -250f;
        private const float OffMapY = 1200f; 
        private const float ReviveDelaySeconds = 6f;
        private const float WarningSeconds = 1.5f;
        private readonly SpriteAnimation _shellAnimation;
        private float _kickGraceTimeRemaining;
        private float _idleTime;
        private float _bowlingDistanceRemaining;
        private bool _isKnockOff;
        public const int ShellWidth = 60;
        public const int ShellHeight = 48;

        internal bool IsBowlingShell { get; set; }

        public override int Width
        {
            get
            {
                return ShellWidth;
            }
        }

        public override int Height
        {
            get
            {
                return ShellHeight;
            }
        }

        public override ProjectileType Type
        {
            get
            {
                return ProjectileType.KoopaShell;
            }
        }

        public override float Rotation
        {
            get
            {
                if (_isKnockOff)
                {
                    return MathHelper.Pi;
                }
                return 0f;
            }
        }

        public override bool RotateAroundCenter
        {
            get
            {
                return _isKnockOff;
            }
        }

        public KoopaShell(ISprite sprite, Vector2 position, Vector2 velocity, bool isEnemyProjectile)
            : base(sprite, position, velocity, isEnemyProjectile)
        {
            _shellAnimation = ProjectileSpriteFactory.CreateShellAnimation();
            Sprite.Update(new GameTime(), _shellAnimation);
        }

        public override void Update(GameTime gameTime)
        {
            if (IsDead)
            {
                return;
            }

            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = System.Math.Min(elapsedSeconds, 1f / 30f);
            Velocity.Y = System.Math.Min(Velocity.Y + Gravity * elapsedSeconds, MaximumFallSpeed);
            Vector2 movement = Velocity * elapsedSeconds;
            if (IsBowlingShell && IsMoving && !_isKnockOff)
            {
                float distance = System.Math.Min(System.Math.Abs(movement.X), _bowlingDistanceRemaining);
                movement.X = System.Math.Sign(movement.X) * distance;
                _bowlingDistanceRemaining -= distance;
                if (_bowlingDistanceRemaining <= 0f)
                {
                    Stop();
                }
            }

            Position += movement;

            if (_isKnockOff)
            {
                if (Position.Y > OffMapY)
                {
                    Kill();
                }

                Sprite.Update(gameTime, _shellAnimation);
                return;
            }

            if (_kickGraceTimeRemaining > 0f)
            {
                _kickGraceTimeRemaining = System.Math.Max(
                    0f, _kickGraceTimeRemaining - elapsedSeconds);
            }

            if (IsMoving)
            {
                _idleTime = 0f;
            }
            else
            {
                _idleTime += elapsedSeconds;
            }

            Sprite.Update(gameTime, _shellAnimation);
        }

        internal void Bounce()
        {
            Velocity.X = -Velocity.X;
        }

        internal bool IsKnockOff
        {
            get
            {
                return _isKnockOff;
            }
        }

        internal bool IsMoving
        {
            get
            {
                return Velocity.X != 0f;
            }
        }

        internal bool CanDamageMario
        {
            get
            {
                return !IsBowlingShell && IsMoving && _kickGraceTimeRemaining == 0f;
            }
        }

        internal void Kick(float direction)
        {
            if (!IsDead && direction != 0f)
            {
                Velocity.X = System.Math.Sign(direction) * MoveSpeed;
                _bowlingDistanceRemaining = IsBowlingShell ? BowlingSlideDistance : 0f;
                _kickGraceTimeRemaining = KickGraceDurationSeconds;
                _idleTime = 0f;
            }
        }

        internal void Stop()
        {
            Velocity.X = 0f;
            _kickGraceTimeRemaining = 0f;
            _idleTime = 0f;
        }
        internal void KnockOff()
        {
            if (IsDead || _isKnockOff)
            {
                return;
            }

            _isKnockOff = true;
            Velocity = new Vector2(0f, KnockOffHop);
        }

        internal bool ShouldRevive
        {
            get
            {
                return !IsBowlingShell && !IsDead && !_isKnockOff && _idleTime >= ReviveDelaySeconds;
            }
        }

        // use tint to flash shell before it revives
        internal bool IsAboutToRevive
        {
            get
            {
                return !IsBowlingShell && !IsDead && !_isKnockOff && _idleTime >= ReviveDelaySeconds - WarningSeconds;
            }
        }

        internal void ResetIdleTImer()
        {
            _idleTime = 0f;
        }
    }
}
