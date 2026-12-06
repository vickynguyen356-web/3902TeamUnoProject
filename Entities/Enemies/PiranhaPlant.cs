using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal class PiranhaPlant : Enemy
    {
        public const int PiranhaWidth = 48;
        public const int PiranhaSegmentHeight = PiranhaWidth * 2;
        public const int PiranhaStackCount = 2;
        public const int PiranhaSegmentSpacing = PiranhaSegmentHeight * 3 / 4;
        public const int PiranhaHeight =
            PiranhaSegmentHeight + (PiranhaStackCount - 1) * PiranhaSegmentSpacing;
        public const int ReferenceTileId = 44;
        private const float StateDuration = 3.0f;
        private const float VerticalSpeed = 180f;

        private readonly SpriteAnimation _piranhaAnimation;
        private readonly float _extendedY;
        private readonly float _pipeTopY;
        private float _stateTimer;
        private PiranhaState _state;

        internal Rectangle? PlayerBounds { get; set; }
        internal bool IsThrown { get; }

        public override bool CollidesWithBlocks
        {
            get { return IsThrown; }
        }

        public override int Width
        {
            get
            {
                return PiranhaWidth;
            }
        }

        public override int Height
        {
            get
            {
                return IsThrown ? PiranhaSegmentHeight : PiranhaHeight;
            }
        }

        public override Rectangle CollisionBounds
        {
            get
            {
                if (_state == PiranhaState.Hidden)
                {
                    return Rectangle.Empty;
                }

                if (IsThrown)
                {
                    // The first eight rows of the sprite are transparent
                    return new Rectangle(
                        (int)Position.X + Width / 8, (int)Position.Y + Height / 4,
                        Width * 3 / 4, Height * 3 / 4);
                }

                return new Rectangle(
                    (int)Position.X + PiranhaWidth / 4,
                    (int)Position.Y + PiranhaHeight / 6,
                    PiranhaWidth / 2,
                    PiranhaHeight * 2 / 3);
            }
        }

        internal enum PiranhaState
        {
            Extended,
            Retracting,
            Hidden,
            Extending
        }

        public PiranhaPlant(ISprite sprite, Vector2 position, int sourceTileId = ReferenceTileId,
            bool isThrown = false)
            : base(sprite, position)
        {
            IsThrown = isThrown;
            _piranhaAnimation = PiranhaSpriteFactory.CreatePiranhaAnimation(sourceTileId);
            _extendedY = position.Y;
            _pipeTopY = position.Y + PiranhaHeight;
            _state = isThrown ? PiranhaState.Extended : PiranhaState.Hidden;
            if (!isThrown)
            {
                Position = new Vector2(position.X, _pipeTopY);
            }

            UpdateAnimation(new GameTime());
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (!IsDead && IsThrown)
            {
                float step = Math.Min(elapsedSeconds, 1f / 30f);
                Position += new Vector2(Velocity.X * step, 0f);
            }
            else if (!IsDead)
            {
                UpdatePipeMovement(elapsedSeconds);
            }
            UpdateAnimation(gameTime);
        }

        private void UpdatePipeMovement(float elapsedSeconds)
        {
            if (IsPlayerTouchingPipe() && _state == PiranhaState.Hidden)
            {
                _stateTimer = 0f;
                return;
            }

            if (_state == PiranhaState.Extended || _state == PiranhaState.Hidden)
            {
                _stateTimer += elapsedSeconds;
                if (_stateTimer >= StateDuration)
                {
                    _stateTimer = 0f;
                    _state = _state == PiranhaState.Extended
                        ? PiranhaState.Retracting
                        : PiranhaState.Extending;
                }
            }
            else if (_state == PiranhaState.Retracting)
            {
                Position = new Vector2(
                    Position.X, Math.Min(_pipeTopY, Position.Y + VerticalSpeed * elapsedSeconds));
                if (Position.Y >= _pipeTopY)
                {
                    _state = PiranhaState.Hidden;
                    _stateTimer = 0f;
                }
            }
            else
            {
                Position = new Vector2(
                    Position.X, Math.Max(_extendedY, Position.Y - VerticalSpeed * elapsedSeconds));
                if (Position.Y <= _extendedY)
                {
                    _state = PiranhaState.Extended;
                    _stateTimer = 0f;
                }
            }
        }

        public override void UpdateGravity(GameTime gameTime)
        {
            if (IsThrown)
            {
                base.UpdateGravity(gameTime);
            }
        }

        private bool IsPlayerTouchingPipe()
        {
            if (!PlayerBounds.HasValue)
            {
                return false;
            }

            Rectangle pipeBounds = new Rectangle(
                (int)Position.X - PiranhaWidth / 2,
                (int)_pipeTopY,
                PiranhaWidth * 2,
                PiranhaHeight);
            Rectangle playerBounds = PlayerBounds.Value;
            return playerBounds.Right >= pipeBounds.Left
                && playerBounds.Left <= pipeBounds.Right
                && playerBounds.Bottom >= pipeBounds.Top
                && playerBounds.Top <= pipeBounds.Bottom;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsThrown)
            {
                base.Draw(spriteBatch);
                return;
            }

            if (_state != PiranhaState.Hidden)
            {
                for (int segment = 0; segment < PiranhaStackCount; segment++)
                {
                    Rectangle segmentBounds = new Rectangle(
                        (int)Position.X,
                        (int)Position.Y + segment * PiranhaSegmentSpacing,
                        PiranhaWidth,
                        PiranhaSegmentHeight);
                    Sprite.Draw(
                        spriteBatch,
                        segmentBounds,
                        StateMachine.FacingDirection,
                        TintColor);
                }
            }
        }

        private void UpdateAnimation(GameTime gameTime)
        {
            Sprite.Update(gameTime, _piranhaAnimation);
        }
    }
}
