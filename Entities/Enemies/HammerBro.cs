using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal class HammerBro : Enemy
    {
        // sprite related fields
        public const int HammerBroWidth = 48;
        public const int HammerBroHeight = 72;
        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _hammerBroAnimations;
        // movement related fields
        private const float RunSpeed = 45f;
        private const float PatrolDistance = 100f;
        private readonly float _leftBound;
        private readonly float _rightBound;
        private const float JumpVelocity = -500f;
        private const float JumpInterval = 5f;
        private float _jumpTimer;
        private FacingDirection _patrolDirection = FacingDirection.Left;
        // hammer fields
        private const float HammerSpeed = 150f;
        private const float HammerVerticalSpeed = -180f;
        private const float ThrowDuration = 0.56f;
        private const float ThrowReleaseTime = 0.28f;
        private readonly TimedProjectileAttack _hammerAttack;

        public override int Width
        {
            get
            {
                return HammerBroWidth;
            }
        }

        public override int Height
        {
            get
            {
                return HammerBroHeight;
            }
        }

        public override bool CanChangeDirectionOnEnemyCollision
        {
            get { return true; }
        }

        public HammerBro(ISprite sprite, Vector2 position)
            : base(sprite, position)
        {
            _hammerAttack = new TimedProjectileAttack(ThrowReleaseTime, ThrowDuration, ThrowHammer);
            _hammerBroAnimations = HammerBroSpriteFactory.CreateHammerBroAnimations();
            _leftBound = position.X - PatrolDistance;
            _rightBound = position.X + PatrolDistance;
            Velocity.X = GetPatrolVelocity();

            UpdateAnimation(new GameTime());
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = System.Math.Min(elapsedSeconds, 1f / 30f);

            if (IsDead)
            {
                Velocity.X = 0f;
                UpdateAnimation(gameTime);
                return;
            }

            // jump every 5 seconds
            _jumpTimer += elapsedSeconds;
            if (_jumpTimer >= JumpInterval)
            {
                Velocity.Y = JumpVelocity;
                _jumpTimer = 0f;
            }

            if (_hammerAttack.IsActive)
            {
                UpdateThrow(elapsedSeconds);
            }
            else
            {
                UpdatePatrol(elapsedSeconds);
            }

            UpdateAnimation(gameTime);
        }

        private void UpdatePatrol(float elapsedSeconds)
        {
            // follow the new direction after hitting a block
            if (Velocity.X < 0f)
            {
                _patrolDirection = FacingDirection.Left;
            }
            else if (Velocity.X > 0f)
            {
                _patrolDirection = FacingDirection.Right;
            }

            Velocity.X = GetPatrolVelocity();
            if (!TryWalk(elapsedSeconds))
            {
                _hammerAttack.Start();
            }
            else if (Position.X <= _leftBound)
            {
                Position = new Vector2(_leftBound, Position.Y);
                _hammerAttack.Start();
            }
            else if (Position.X >= _rightBound)
            {
                Position = new Vector2(_rightBound, Position.Y);
                _hammerAttack.Start();
            }
        }

        private void UpdateThrow(float elapsedSeconds)
        {
            Velocity.X = 0f;
            if (!_hammerAttack.Update(elapsedSeconds))
            {
                return;
            }

            // walk in the opposite direction after throwing
            if (_patrolDirection == FacingDirection.Left)
            {
                _patrolDirection = FacingDirection.Right;
            }
            else
            {
                _patrolDirection = FacingDirection.Left;
            }

            Velocity.X = GetPatrolVelocity();
        }

        private float GetPatrolVelocity()
        {
            if (_patrolDirection == FacingDirection.Left)
            {
                return -RunSpeed;
            }

            return RunSpeed;
        }

        private void ThrowHammer()
        {
            float direction = 1f;
            if (StateMachine.FacingDirection == FacingDirection.Left)
            {
                direction = -1f;
            }

            float hammerX;
            if (direction < 0f)
            {
                hammerX = Position.X - Hammer.HammerWidth;
            }
            else
            {
                hammerX = Position.X + Width;
            }

            Vector2 hammerPosition = new Vector2(hammerX, Position.Y);
            Vector2 hammerVelocity = new Vector2(direction * HammerSpeed, HammerVerticalSpeed);
            QueueProjectile(
                ProjectileType.Hammer,
                hammerPosition,
                hammerVelocity);
        }

        private void UpdateAnimation(GameTime gameTime)
        {
            StateMachine.Update(Velocity);
            EntityAnimationState animationState;

            if (_hammerAttack.IsActive)
            {
                animationState = EntityAnimationState.ThrowHammer;
            }
            else
            {
                animationState = StateMachine.AnimationState;
            }

            SpriteAnimation animation;
            if (_hammerBroAnimations.TryGetValue(animationState, out animation))
            {
                Sprite.Update(gameTime, animation);
            }
            else
            {
                Sprite.Update(gameTime, _hammerBroAnimations[EntityAnimationState.Idle]);
            }
        }
    }
}
