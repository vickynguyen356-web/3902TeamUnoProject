using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.Audio;

namespace TeamUno.Mario.Entities.Player
{
    internal class MarioPlayer : IPlayer, IProjectileEmitter, ICollidable
    {
        public const int StandingHeight = 96;
        private const float DamageInvulnerabilityDurationSeconds = 2.5f;
        private const float SwimAcceleration = 700f;
        private const float SwimItemDurationSeconds = 10f;
        private const float SlowItemDurationSeconds = 5f;
        private const float SlowItemSpeedMultiplier = 0.5f;
        private const float MaximumSwimSpeed = 270f;
        private const float SwimGravity = 420f;
        private const float SwimStrokeVelocity = -318f;
        private const float MaximumSwimRiseSpeed = 318f;
        private const float MaximumSwimFallSpeed = 180f;
        private const int SmallHeight = 48;
        private const int BodyWidth = 48;
        private const int CrouchingHeight = 66;
        private const float HorizontalAcceleration = 1034f;
        private const float MaximumHorizontalSpeed = 270f;
        private const float SprintSpeedMultiplier = 1.67f;
        private const float SprintAccelerationMultiplier = 1.66f;
        private const float HorizontalFrictionPerFrame = 0.94f;
        private const float Gravity = 3105f;
        private const float MaximumFallSpeed = 675f;
        private const float JumpVelocity = -657f;
        private const float JumpHoldAcceleration = -2225f;
        private const float DeathLaunchVelocity = -700f;
        private const float DeathGravity = 1400f;
        private const float MaximumDeathFallSpeed = 900f;

        private float _damageInvulnerabilityTimeRemaining;
        private readonly PlayerStateMachine _stateMachine;
        private readonly MarioVineClimb _vineClimb;
        private readonly MarioAppearance _appearance;
        private readonly MarioFireballs _fireballs;
        private readonly List<IProjectile> _projectiles = new List<IProjectile>();
        private readonly IReadOnlyList<IProjectile> _readOnlyProjectiles;
        private readonly Vector2 _startingPosition;
        private Vector2 _position;
        private Vector2 _velocity;
        private float _deathAnimationVelocityY;
        private bool _isGrounded;
        private bool _isUnderwater;
        private float _swimItemTimeRemaining;
        private float _slowItemTimeRemaining;
        private FacingDirection _facingDirection = FacingDirection.Left;
        private float _movementDirection;
        private bool _jumpRequested;
        private bool _isJumpHeld;
        private bool _isSprinting;
        private bool _playJumpSoundPending;
        private bool _fireballRequested;
        private bool _pipeEntryRequested;
        private Rectangle? _touchedFlagpole;
        private float _speedMultiplier = 1f;
        private bool _isGravityReversed;

        public float SpeedMultiplier
        {
            get
            {
                return _speedMultiplier;
            }
        }

        public bool IsGravityReversed
        {
            get
            {
                return _isGravityReversed;
            }
        }

        public float GravityDirection
        {
            get
            {
                if (IsGravityReversed)
                {
                    return -1f;
                }

                return 1f;
            }
        }

        private bool IsSwimmingOnLand
        {
            get { return !_isUnderwater && _swimItemTimeRemaining > 0f; }
        }

        public bool IsSlowedByItem => _slowItemTimeRemaining > 0f;

        public float SlowdownElapsedSeconds => SlowItemDurationSeconds - _slowItemTimeRemaining;

        public bool IsSwimming
        {
            get
            {
                return _isUnderwater || IsSwimmingOnLand;
            }
        }

        public IReadOnlyList<IProjectile> Projectiles
        {
            get
            {
                return _readOnlyProjectiles;
            }
        }

        public Vector2 Position
        {
            get
            {
                return _position;
            }
            private set
            {
                _position = value;
            }
        }

        public Vector2 Velocity
        {
            get
            {
                return _velocity;
            }
        }

        public bool IsGrounded
        {
            get
            {
                return _isGrounded;
            }
            private set
            {
                _isGrounded = value;
            }
        }

        public bool IsSmall
        {
            get
            {
                return _stateMachine.IsSmall;
            }
        }

        public PlayerForm Form
        {
            get
            {
                return _stateMachine.Form;
            }
        }

        public bool IsCrouching
        {
            get
            {
                return _stateMachine.IsCrouching;
            }
        }

        internal float MovementInput
        {
            get
            {
                return _movementDirection;
            }
        }

        public bool IsDead
        {
            get
            {
                return _stateMachine.IsDead;
            }
        }

        public bool IsChangingForm
        {
            get
            {
                return _stateMachine.IsChangingForm;
            }
        }

        public bool IsSlidingOnFlagpole
        {
            get
            {
                return _touchedFlagpole.HasValue;
            }
        }

        internal Rectangle? TouchedFlagpole
        {
            get
            {
                return _touchedFlagpole;
            }
        }

        internal bool IsClimbingVine
        {
            get
            {
                return _vineClimb.IsClimbing;
            }
        }

        public bool IsStarActive
        {
            get
            {
                return _stateMachine.IsStarActive;
            }
        }

        internal bool IsDamageFlashDim
        {
            get
            {
                return !IsDead && _damageInvulnerabilityTimeRemaining > 0f && _appearance.IsDamageFlashDim;
            }
        }

        public EntityAnimationState AnimationState
        {
            get
            {
                return _stateMachine.AnimationState;
            }
        }

        public FacingDirection FacingDirection
        {
            get
            {
                return _facingDirection;
            }
            private set
            {
                _facingDirection = value;
            }
        }

        public Rectangle Bounds
        {
            get
            {
                int bodyHeight = StandingHeight;
                if (IsSmall)
                {
                    bodyHeight = SmallHeight;
                }
                else if (IsCrouching)
                {
                    bodyHeight = CrouchingHeight;
                }

                return new Rectangle((int)Position.X, (int)Position.Y, BodyWidth, bodyHeight);
            }
        }

        public MarioPlayer(ISprite sprite, Vector2 position, PlayerForm startingForm = PlayerForm.Super)
        {
            _appearance = new MarioAppearance(sprite);
            _stateMachine = new PlayerStateMachine(startingForm);
            _vineClimb = new MarioVineClimb(this);
            _fireballs = new MarioFireballs();
            _readOnlyProjectiles = _projectiles.AsReadOnly();
            _startingPosition = position;
            _position = position;
            UpdateAnimation(new GameTime());
        }

        public void Move(float movementDirection)
        {
            _movementDirection = MathHelper.Clamp(movementDirection, -1, 1);
        }

        internal void SetMovementEffects(float speedMultiplier, bool reverseGravity)
        {
            speedMultiplier = Math.Max(0.1f, speedMultiplier);
            if (speedMultiplier < _speedMultiplier)
            {
                _velocity.X *= speedMultiplier / _speedMultiplier;
            }

            _speedMultiplier = speedMultiplier;
            if (_isGravityReversed != reverseGravity && !IsChangingForm)
            {
                _isGravityReversed = reverseGravity;
                _vineClimb.Stop();
                IsGrounded = false;
            }
        }

        internal void StartItemSwimming()
        {
            _swimItemTimeRemaining = SwimItemDurationSeconds;
            _vineClimb.Stop();
            SetCrouching(false);
        }

        internal void StartItemSlowdown()
        {
            if (!IsSlowedByItem)
            {
                _velocity.X *= SlowItemSpeedMultiplier;
            }

            _slowItemTimeRemaining = SlowItemDurationSeconds;
        }

        private void ResetMovementEffects()
        {
            _swimItemTimeRemaining = 0f;
            _slowItemTimeRemaining = 0f;
            _speedMultiplier = 1f;
            _isGravityReversed = false;
        }

        public void SetSprinting(bool sprinting)
        {
            _isSprinting = sprinting && !IsDead;
        }

        public void Jump()
        {
            if (IsClimbingVine)
            {
                _vineClimb.Stop();
            }

            _jumpRequested = true;
        }

        public void Climb(float direction)
        {
            _vineClimb.SetDirection(direction);
        }

        public void ThrowFireball()
        {
            _fireballRequested = true;
        }

        public void RequestPipeEntry()
        {
            _pipeEntryRequested = true;
        }

        internal bool IsPipeEntryRequested
        {
            get
            {
                return _pipeEntryRequested;
            }
        }

        internal void ClearPipeEntryRequest()
        {
            _pipeEntryRequested = false;
        }

        public void ClearProjectiles()
        {
            _projectiles.Clear();
        }

        internal void AddProjectile(IProjectile projectile)
        {
            ArgumentNullException.ThrowIfNull(projectile);
            _projectiles.Add(projectile);
        }

        public void ActivateStar()
        {
            _stateMachine.ActivateStar();
            _appearance.ResetStarColors();
        }

        public void BeginFormTransition(PlayerForm targetForm)
        {
            int previousHeight = Bounds.Height;
            if (_stateMachine.BeginFormTransition(targetForm))
            {
                _vineClimb.Stop();
                PreserveFeetPosition(previousHeight);
                StartFormTransitionAnimation();
                SoundPlayer.Play("Audio/SoundEffects/powerup");
            }
        }

        internal void UpdateState(float elapsedSeconds)
        {
            int previousHeight = Bounds.Height;
            bool wasChangingForm = IsChangingForm;
            _fireballs.Update(elapsedSeconds);
            _swimItemTimeRemaining = Math.Max(0f, _swimItemTimeRemaining - elapsedSeconds);
            _slowItemTimeRemaining = Math.Max(0f, _slowItemTimeRemaining - elapsedSeconds);
            _damageInvulnerabilityTimeRemaining = Math.Max(
                0f, _damageInvulnerabilityTimeRemaining - elapsedSeconds);
            _vineClimb.Update(elapsedSeconds);

            _appearance.UpdateDamageFlash(elapsedSeconds, IsDead, _damageInvulnerabilityTimeRemaining > 0f);
            if (wasChangingForm)
            {
                ClearInputRequests();
            }

            _stateMachine.UpdateStar(elapsedSeconds);
            _appearance.UpdateStarColors(elapsedSeconds, IsStarActive, IsDead);
            _stateMachine.UpdateThrowTimer(elapsedSeconds);
            _stateMachine.UpdateFormTransition(elapsedSeconds);
            if (wasChangingForm && !IsChangingForm)
            {
                PreserveFeetPosition(previousHeight);
                _appearance.EndFormTransition();
            }
        }

        internal void UpdateVelocity(float elapsedSeconds, bool isJumpHeld = false)
        {
            if (IsChangingForm)
            {
                ClearInputRequests();
                return;
            }

            _isJumpHeld = isJumpHeld;

            if (!IsDead)
            {
                UpdateHorizontalVelocity(elapsedSeconds);

                bool repeatSwimStroke = IsSwimmingOnLand
                    && isJumpHeld && _velocity.Y * GravityDirection >= 0f;
                if ((_jumpRequested || repeatSwimStroke) && (IsGrounded || IsSwimming) && !IsCrouching)
                {
                    if (IsSwimming)
                    {
                        _velocity.Y = SwimStrokeVelocity * GravityDirection;
                        SoundPlayer.Play("Audio/SoundEffects/stompswim");
                    }
                    else
                    {
                        _velocity.Y = JumpVelocity * GravityDirection;
                        _playJumpSoundPending = true;
                    }
                    IsGrounded = false;
                }
            }

            if (_fireballRequested)
            {
                IProjectile fireball = _fireballs.TryThrow(_stateMachine, Bounds, FacingDirection);
                if (fireball != null)
                {
                    _projectiles.Add(fireball);
                }
            }

            if (IsSlidingOnFlagpole)
            {
                ClearInputRequests();
                return;
            }

            if (_vineClimb.TryUpdateVelocity(MovementInput))
            {
                ClearInputRequests();
                return;
            }

            ApplyGravity(elapsedSeconds);

            ClearInputRequests();
        }

        internal void ApplyGravity(float elapsedSeconds, float maximumFallSpeed = MaximumFallSpeed)
        {
            float verticalSpeed = _velocity.Y * GravityDirection;
            if (IsSwimming)
            {
                verticalSpeed = MathHelper.Clamp(
                    verticalSpeed + SwimGravity * elapsedSeconds,
                    -MaximumSwimRiseSpeed,
                    MaximumSwimFallSpeed);
            }
            else
            {
                float gravity = Gravity;
                if (_isJumpHeld && verticalSpeed < 0f)
                {
                    gravity += JumpHoldAcceleration;
                }

                verticalSpeed = Math.Min(maximumFallSpeed, verticalSpeed + gravity * elapsedSeconds);
            }

            _velocity.Y = verticalSpeed * GravityDirection;
        }

        internal void SetHorizontalVelocity(float speed)
        {
            _velocity.X = speed;
            if (speed > 0f)
            {
                FacingDirection = FacingDirection.Right;
            }
            else if (speed < 0f)
            {
                FacingDirection = FacingDirection.Left;
            }
        }

        private void UpdateHorizontalVelocity(float elapsedSeconds)
        {
            float acceleration = HorizontalAcceleration;
            float maximumSpeed = MaximumHorizontalSpeed;
            if (IsSwimming)
            {
                acceleration = SwimAcceleration;
                maximumSpeed = MaximumSwimSpeed;
            }
            else if (_isSprinting)
            {
                acceleration = HorizontalAcceleration * SprintAccelerationMultiplier;
                maximumSpeed = MaximumHorizontalSpeed * SprintSpeedMultiplier;
            }

            float speedMultiplier = SpeedMultiplier;
            if (IsSlowedByItem)
            {
                speedMultiplier *= SlowItemSpeedMultiplier;
            }

            acceleration *= speedMultiplier;
            maximumSpeed *= speedMultiplier;
            float movementDirection = MovementInput;

            if (movementDirection != 0)
            {
                if (movementDirection > 0)
                {
                    FacingDirection = FacingDirection.Right;
                }
                else
                {
                    FacingDirection = FacingDirection.Left;
                }
            }

            if (movementDirection != 0 && !IsCrouching)
            {
                float accelerationMultiplier = 1f;
                if (!IsGrounded && _isSprinting && _velocity.X * movementDirection < 0f)
                {
                    accelerationMultiplier = 0.35f;
                }

                _velocity.X += movementDirection * acceleration * accelerationMultiplier * elapsedSeconds;
                _velocity.X = MathHelper.Clamp(_velocity.X, -maximumSpeed, maximumSpeed);
                return;
            }

            _velocity.X *= (float)Math.Pow(HorizontalFrictionPerFrame, elapsedSeconds * 60f);
            if (Math.Abs(_velocity.X) < 1f)
            {
                _velocity.X = 0f;
            }
        }

        internal void UpdatePosition(float elapsedSeconds)
        {
            if (IsChangingForm)
            {
                return;
            }

            Position = Position + _velocity * elapsedSeconds;
            if (IsSwimming && Position.Y < 0f)
            {
                Position = new Vector2(Position.X, 0f);
                _velocity.Y = Math.Max(0f, _velocity.Y);
            }
            IsGrounded = false;
        }

        internal void ApplyMotion(Vector2 position, Vector2 velocity, bool isGrounded)
        {
            Position = position;
            _velocity = velocity;
            IsGrounded = isGrounded;
        }

        internal void BounceFromSpring()
        {
            Vector2 velocity = _velocity;
            velocity.Y = -990f * GravityDirection;
            ApplyMotion(Position, velocity, isGrounded: false);
        }

        internal void EnterArea(Vector2 spawnFeet, bool isUnderwater = false)
        {
            ResetMovementEffects();
            _isUnderwater = isUnderwater;
            _fireballs.Reset();
            _isSprinting = false;
            _isJumpHeld = false;
            _vineClimb.Stop();
            SetCrouching(false);
            Position = new Vector2(spawnFeet.X, spawnFeet.Y - Bounds.Height);
            _velocity = Vector2.Zero;
            IsGrounded = false;
            _playJumpSoundPending = false;
            _vineClimb.ClearInput();
            ClearPipeEntryRequest();
            StopFlagpoleSlide();
            ClearInputRequests();
            ClearProjectiles();
            UpdateAnimation(new GameTime());
        }

        internal void EnterPipe(Vector2 position, bool isUnderwater, string exitDirection)
        {
            SetCrouching(false);
            EnterArea(new Vector2(position.X, position.Y + Bounds.Height), isUnderwater);

            Vector2 exitOffset = Vector2.Zero;
            Vector2 exitVelocity = Vector2.Zero;
            if (string.Equals(exitDirection, "UP", StringComparison.OrdinalIgnoreCase))
            {
                Position = new Vector2(position.X, position.Y - Bounds.Height);
                IsGrounded = true;
            }
            else if (string.Equals(exitDirection, "DOWN", StringComparison.OrdinalIgnoreCase))
            {
                exitOffset.Y = 32f;
                exitVelocity.Y = 180f;
            }
            else if (string.Equals(exitDirection, "LEFT", StringComparison.OrdinalIgnoreCase))
            {
                exitOffset.X = -32f;
                exitVelocity.X = -180f;
                FacingDirection = FacingDirection.Left;
            }
            else if (string.Equals(exitDirection, "RIGHT", StringComparison.OrdinalIgnoreCase))
            {
                exitOffset.X = 32f;
                exitVelocity.X = 180f;
                FacingDirection = FacingDirection.Right;
            }

            Position += exitOffset;
            _velocity = exitVelocity;
        }

        internal void RequestFlagpoleSlide(Rectangle flagpoleBounds)
        {
            _vineClimb.Stop();
            _touchedFlagpole = flagpoleBounds;
            ClearInputRequests();
        }

        internal void TryClimbVine(Rectangle vineBounds)
        {
            _vineClimb.TryClimb(vineBounds);
        }

        internal void CompleteVineClimb(Vector2 position)
        {
            _vineClimb.Complete(position);
        }

        internal void StopFlagpoleSlide()
        {
            _touchedFlagpole = null;
        }

        internal void DieFromFall()
        {
            if (IsDead)
            {
                return;
            }

            _stateMachine.Die();
            _vineClimb.Stop();
            _velocity = Vector2.Zero;
            ClearInputRequests();
        }

        internal void BeginDeathAnimation()
        {
            _velocity = Vector2.Zero;
            _deathAnimationVelocityY = DeathLaunchVelocity;
        }

        internal void UpdateDeathAnimation(float elapsedSeconds)
        {
            if (!IsDead || elapsedSeconds <= 0f)
            {
                return;
            }

            Position = new Vector2(
                Position.X,
                Position.Y + _deathAnimationVelocityY * elapsedSeconds);
            _deathAnimationVelocityY = Math.Min(
                MaximumDeathFallSpeed,
                _deathAnimationVelocityY + DeathGravity * elapsedSeconds);
        }

        internal void UpdateAnimation(GameTime gameTime)
        {
            bool isDrifting = IsGrounded
                && !IsSwimming
                && MovementInput != 0f
                && _velocity.X * MovementInput < -1f;
            Vector2 animationVelocity = new Vector2(_velocity.X, _velocity.Y * GravityDirection);
            _stateMachine.UpdateAnimationState(
                IsGrounded,
                animationVelocity,
                IsSlidingOnFlagpole || IsClimbingVine,
                IsSwimming,
                isDrifting);

            if (_playJumpSoundPending)
            {
                _playJumpSoundPending = false;
                if (!IsClimbingVine)
                {
                    string jumpSound = "Audio/SoundEffects/jump";
                    if (IsSmall)
                    {
                        jumpSound = "Audio/SoundEffects/jumpsmall";
                    }
                    SoundPlayer.Play(jumpSound);
                }
            }

            _appearance.Update(gameTime, this, _isSprinting);
        }

        public void Reset()
        {
            ResetMovementEffects();
            _damageInvulnerabilityTimeRemaining = 0f;
            _fireballs.Reset();
            _isSprinting = false;
            _isJumpHeld = false;
            _isUnderwater = false;
            Position = _startingPosition;
            _velocity = Vector2.Zero;
            _deathAnimationVelocityY = 0f;
            ClearInputRequests();
            ClearProjectiles();
            ClearPipeEntryRequest();
            IsGrounded = false;
            StopFlagpoleSlide();
            _vineClimb.Reset();
            _playJumpSoundPending = false;
            FacingDirection = FacingDirection.Left;
            _stateMachine.Reset();
            _appearance.Reset();
            UpdateAnimation(new GameTime());
        }

        internal void Respawn()
        {
            Reset();
            _stateMachine.Reset(PlayerForm.Small);
            UpdateAnimation(new GameTime());
        }

        public void TakeDamage()
        {
            if (IsDead
                || IsChangingForm
                || IsStarActive
                || _damageInvulnerabilityTimeRemaining > 0f)
            {
                return;
            }

            StartInvulnerabilityFrames();
            int previousHeight = Bounds.Height;
            _stateMachine.TakeDamage();
            PreserveFeetPosition(previousHeight);
            _fireballRequested = false;

            if (IsChangingForm)
            {
                StartFormTransitionAnimation();
                SoundPlayer.Play("Audio/SoundEffects/pipepowerdown");
                return;
            }

            if (IsDead)
            {
                _vineClimb.Stop();
                _velocity.X = 0;
                _movementDirection = 0;
                _jumpRequested = false;
            }
        }

        private void StartInvulnerabilityFrames()
        {
            _damageInvulnerabilityTimeRemaining = DamageInvulnerabilityDurationSeconds;
            _appearance.StartDamageFlash();
        }

        public void SetCrouching(bool crouching)
        {
            if (crouching && IsClimbingVine)
            {
                return;
            }

            int previousHeight = Bounds.Height;
            _stateMachine.SetCrouching(crouching && !IsSwimming);
            PreserveFeetPosition(previousHeight);
        }

        private void StartFormTransitionAnimation()
        {
            ClearInputRequests();
            _appearance.StartFormTransition(
                _stateMachine.TransitionStartForm, _stateMachine.TransitionTargetForm);
        }

        internal void ClearControls()
        {
            ClearInputRequests();
            ClearPipeEntryRequest();
            _vineClimb.ClearInput();
            _isSprinting = false;
            _isJumpHeld = false;
        }

        private void ClearInputRequests()
        {
            _movementDirection = 0;
            _jumpRequested = false;
            _fireballRequested = false;
        }

        private void PreserveFeetPosition(int previousHeight)
        {
            if (IsGravityReversed)
            {
                return;
            }

            int heightChange = Bounds.Height - previousHeight;
            Position = new Vector2(Position.X, Position.Y - heightChange);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _appearance.Draw(spriteBatch, this);
        }
    }
}
