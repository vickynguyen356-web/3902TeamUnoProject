using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal sealed class DecoyCoin : FloatingCoin
    {
        private const int ShortJumpCount = 3;
        private const int TriggerDistance = 56;
        private const float JumpDistance = 192f;
        private const float JumpHeight = 48f;
        private const float JumpDurationSeconds = 0.48f;
        private const float FinalJumpHeight = 120f;
        private const float FinalJumpDurationSeconds = 0.8f;
        private const float BehindPlayerDistance = 48f;

        private int _jumpCount;
        private Vector2 _jumpStart;
        private float _landingX;
        private float _jumpElapsed;
        private float _jumpDuration;
        private float _jumpHeight;

        public bool IsJumping
        {
            get { return _jumpCount > 0 && _jumpElapsed < _jumpDuration; }
        }

        public bool CanBeCollected
        {
            get { return _jumpCount > ShortJumpCount && !IsJumping; }
        }

        public DecoyCoin(Vector2 position, ISprite sprite)
            : base(position, sprite)
        {
        }

        public void TryJumpAway(Rectangle playerBounds, int levelWidth)
        {
            Rectangle triggerBounds = Bounds;
            triggerBounds.Inflate(TriggerDistance, TriggerDistance / 2);
            if (IsBeingThrown || IsJumping || _jumpCount > ShortJumpCount
                || !triggerBounds.Intersects(playerBounds))
            {
                return;
            }

            bool playerIsOnRight = playerBounds.Center.X > Bounds.Center.X;
            float targetX;
            if (_jumpCount == ShortJumpCount)
            {
                // jump over Mario on the last approach
                targetX = playerIsOnRight
                    ? playerBounds.Right + BehindPlayerDistance
                    : playerBounds.Left - Width - BehindPlayerDistance;
                _jumpHeight = FinalJumpHeight;
                _jumpDuration = FinalJumpDurationSeconds;
            }
            else
            {
                targetX = Position.X + (playerIsOnRight ? -JumpDistance : JumpDistance);
                _jumpHeight = JumpHeight;
                _jumpDuration = JumpDurationSeconds;
            }

            _jumpCount++;
            _jumpElapsed = 0f;
            _jumpStart = Position;
            _landingX = Math.Clamp(targetX, 0f, Math.Max(0, levelWidth - Width));
        }

        public override void Update(GameTime gameTime)
        {
            if (IsJumping)
            {
                float elapsedSeconds = Math.Min((float)gameTime.ElapsedGameTime.TotalSeconds, MaximumElapsedSeconds);
                _jumpElapsed = Math.Min(_jumpDuration, _jumpElapsed + elapsedSeconds);
                float progress = _jumpElapsed / _jumpDuration;
                float height = 4f * _jumpHeight * progress * (1f - progress);
                Position = new Vector2(MathHelper.Lerp(_jumpStart.X, _landingX, progress), _jumpStart.Y - height);
            }

            base.Update(gameTime);
        }
    }
}
