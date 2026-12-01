using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Audio;
using TeamUno.Mario.Entities;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal class Bowser : Enemy
    {
        // sprite fields
        public const int BowserWidth = 96;
        public const int BowserHeight = 96;
        // animation fields
        private const float WalkSpeed = 45f;
        private const float PatrolDistance = 150f;
        private readonly float _leftBound;
        private readonly float _rightBound;
        private const float FireSpeed = 150f;
        private const float FireInterval = 2.5f;
        private const float SpitFireDuration = 0.6f;
        private const float FireReleaseTime = 0.28f;
        private const float MouthHeight = 24f;
        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _bowserAnimations;
        private readonly TimedProjectileAttack _fireAttack;
        private float _fireTimer;
        private const float HearingDistance = 1000f;
        public Vector2? ListenerPosition { get; set; }
        // health fields
        public const int MaximumHealth = 3;
        public int Health { get; private set; } = MaximumHealth;
        private const float HitFlashDuration = 0.25f;
        private const int MaximumFirePower = 5;
        private const float SpeedIncreasePerHit = 0.25f;
        private float _hitFlashTimer;
        private float _powerFlashTimer;
        private int _firePower;
        public bool AbsorbsFireballs { get; set; }

        private float SpeedMultiplier
        {
            get
            {
                return 1f + _firePower * SpeedIncreasePerHit;
            }
        }

        public override int Width
        {
            get
            {
                return BowserWidth;
            }
        }

        public override int Height
        {
            get
            {
                return BowserHeight;
            }
        }

        protected override Color TintColor
        {
            get
            {
                if (_hitFlashTimer > 0f)
                {
                    return Color.Red;
                }
                if (_powerFlashTimer > 0f)
                {
                    return Color.Yellow;
                }

                return Color.Lerp(Color.White, Color.OrangeRed, _firePower / (float)MaximumFirePower);
            }
        }

        private bool IsListenerInRange()
        {
            if (ListenerPosition == null)
            {
                return true; // always playing
            }

            Vector2 center = Position + new Vector2(Width / 2f, Height / 2f);
            return Vector2.Distance(center, ListenerPosition.Value) <= HearingDistance;
        }

        public Bowser(ISprite sprite, Vector2 position)
            : base(sprite, position)
        {
            _fireAttack = new TimedProjectileAttack(FireReleaseTime, SpitFireDuration, ReleaseFire);
            _bowserAnimations = BowserSpriteFactory.CreateBowserAnimations();
            _leftBound = position.X - PatrolDistance;
            _rightBound = position.X + PatrolDistance;
            Velocity.X = -WalkSpeed;

            UpdateAnimation(new GameTime());
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = System.Math.Min(elapsedSeconds, 1f / 30f);

            if (IsDead)
            {
                Velocity.X = 0f;
                _fireAttack.Cancel();
                UpdateAnimation(gameTime);
                return;
            }

            _fireTimer = _fireTimer + elapsedSeconds;

            if (_fireAttack.IsActive)
            {
                UpdateSpitFire(elapsedSeconds);
            }
            else
            {
                UpdatePatrol(elapsedSeconds);
                if (_fireTimer >= FireInterval / SpeedMultiplier)
                {
                    SpitFire();
                }
            }

            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer = System.Math.Max(0f, _hitFlashTimer - elapsedSeconds);
            }
            if (_powerFlashTimer > 0f)
            {
                _powerFlashTimer = System.Math.Max(0f, _powerFlashTimer - elapsedSeconds);
            }

            UpdateAnimation(gameTime);
        }

        public void SpitFire()
        {
            if (IsDead || _fireAttack.IsActive)
            {
                return;
            }

            _fireAttack.Start();
            _fireTimer = 0f;
            StateMachine.Update(Velocity);
            Velocity.X = 0f;
        }

        private void UpdatePatrol(float elapsedSeconds)
        {
            if (!TryWalk(elapsedSeconds))
            {
                Velocity.X = -Velocity.X;
            }

            if (Position.X <= _leftBound)
            {
                Position = new Vector2(_leftBound, Position.Y);
                Velocity.X = WalkSpeed * SpeedMultiplier;
            }
            else if (Position.X >= _rightBound)
            {
                Position = new Vector2(_rightBound, Position.Y);
                Velocity.X = -WalkSpeed * SpeedMultiplier;
            }
        }

        private void UpdateSpitFire(float elapsedSeconds)
        {
            if (_fireAttack.Update(elapsedSeconds * SpeedMultiplier))
            {
                if (StateMachine.FacingDirection == FacingDirection.Left)
                {
                    Velocity.X = -WalkSpeed * SpeedMultiplier;
                }
                else
                {
                    Velocity.X = WalkSpeed * SpeedMultiplier;
                }
            }
        }

        private void ReleaseFire()
        {
            if (IsListenerInRange())
            {
                SoundPlayer.Play("Audio/SoundEffects/fire");
            }

            float direction;
            if (StateMachine.FacingDirection == FacingDirection.Left)
            {
                direction = -1f;
            }
            else
            {
                direction = 1f;
            }

            float fireX;
            if (direction < 0f)
            {
                fireX = Position.X - BowserFire.FireWidth;
            }
            else
            {
                fireX = Position.X + Width;
            }

            float fireY = Position.Y + MouthHeight - BowserFire.FireHeight / 2f;
            Vector2 firePosition = new Vector2(fireX, fireY);
            Vector2 fireVelocity = new Vector2(direction * FireSpeed * SpeedMultiplier, 0f);
            QueueProjectile(
                ProjectileType.BowserFire,
                firePosition,
                fireVelocity);
        }

        private void UpdateAnimation(GameTime gameTime)
        {
            if (_fireAttack.IsActive && !IsDead)
            {
                StateMachine.Update(Velocity);
                Sprite.Update(gameTime, _bowserAnimations[EntityAnimationState.SpitFire]);
            }
            else
            {
                UpdateMovementAnimation(gameTime, _bowserAnimations);
            }
        }

        public void TakeFireballHit()
        {
            if (IsDead)
            {
                return;
            }
            if (!AbsorbsFireballs)
            {
                TakeDamage();
                if (IsDead)
                {
                    return;
                }
            }

            _firePower = System.Math.Min(MaximumFirePower, _firePower + 1);
            _powerFlashTimer = HitFlashDuration;
            if (!_fireAttack.IsActive && Velocity.X != 0f)
            {
                Velocity.X = System.Math.Sign(Velocity.X) * WalkSpeed * SpeedMultiplier;
            }
        }

        public override void TakeDamage()
        {
            if (IsDead)
            {
                return;
            }

            Health = System.Math.Max(0, Health - 1);
            _hitFlashTimer = HitFlashDuration;

            // bowser has no more health
            if (Health <= 0)
            {
                SoundPlayer.Play("Audio/SoundEffects/bowserfall");
                Kill();
            }
        }
    }
}
