using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Audio;

namespace TeamUno.Mario.Entities.Player
{
    internal sealed class MarioVineClimb
    {
        private const float VineClimbSpeed = 180f;
        private const float VineRegrabLockoutSeconds = 0.25f;
        private readonly MarioPlayer _player;
        private bool _isClimbing;
        private float _climbDirection;
        private float _vineRegrabLockoutRemaining;

        public bool IsClimbing
        {
            get
            {
                return _isClimbing;
            }
        }

        public MarioVineClimb(MarioPlayer player)
        {
            _player = player;
        }

        public void SetDirection(float direction)
        {
            _climbDirection = MathHelper.Clamp(direction, -1, 1);
        }

        public void Update(float elapsedSeconds)
        {
            _vineRegrabLockoutRemaining = Math.Max(
                0f, _vineRegrabLockoutRemaining - elapsedSeconds);
        }

        public void TryClimb(Rectangle vineBounds)
        {
            if (_player.IsDead || _player.IsChangingForm || _player.IsSwimming
                || _vineRegrabLockoutRemaining > 0f || (_climbDirection == 0 && !_isClimbing))
            {
                return;
            }

            if (!_isClimbing)
            {
                SoundPlayer.Play("Audio/SoundEffects/vine");
            }

            _isClimbing = true;
            _player.SetCrouching(false);

            Rectangle playerBounds = _player.Bounds;
            float maximumY = vineBounds.Bottom - playerBounds.Height;
            float minimumY = Math.Min(vineBounds.Top, maximumY);
            float positionY = MathHelper.Clamp(
                _player.Position.Y, minimumY, maximumY);
            Vector2 position = new Vector2(vineBounds.Center.X - playerBounds.Width / 2f, positionY);
            bool reachedSupport = positionY >= maximumY && _climbDirection >= 0;
            if (_player.IsGravityReversed)
            {
                reachedSupport = positionY <= minimumY && _climbDirection <= 0;
            }
            bool reachedLimit = (positionY <= minimumY && _climbDirection < 0)
                || (positionY >= maximumY && _climbDirection > 0);
            float verticalVelocity = _climbDirection * VineClimbSpeed;
            if (reachedLimit)
            {
                verticalVelocity = 0;
            }

            _player.ApplyMotion(position, new Vector2(0, verticalVelocity), reachedSupport);
        }

        public bool TryUpdateVelocity(float movementDirection)
        {
            if (_isClimbing && movementDirection == 0)
            {
                Vector2 velocity = new Vector2(0, _climbDirection * VineClimbSpeed);
                _player.ApplyMotion(_player.Position, velocity, _player.IsGrounded);
                return true;
            }

            if (_isClimbing)
            {
                Stop();
            }

            return false;
        }

        public void Complete(Vector2 position)
        {
            Stop();
            _player.ApplyMotion(position, Vector2.Zero, isGrounded: false);
        }

        public void Stop()
        {
            if (_isClimbing)
            {
                _vineRegrabLockoutRemaining = VineRegrabLockoutSeconds;
            }

            _isClimbing = false;
            Vector2 velocity = new Vector2(_player.Velocity.X, 0);
            _player.ApplyMotion(_player.Position, velocity, _player.IsGrounded);
        }

        public void ClearInput()
        {
            _climbDirection = 0;
        }

        public void Reset()
        {
            _isClimbing = false;
            _climbDirection = 0;
        }
    }
}
