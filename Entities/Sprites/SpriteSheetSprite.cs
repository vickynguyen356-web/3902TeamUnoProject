using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Sprites
{
    internal class SpriteSheetSprite : ISprite
    {
        private readonly Texture2D _spriteSheetTexture;
        private readonly float _spriteScale;
        private readonly float _verticalScale;
        private SpriteAnimation _currentAnimation;
        private readonly bool _useSpriteEffects;
        private float _frameTimer;
        private int _frameIndex;

        public SpriteSheetSprite(
            Texture2D spriteSheetTexture,
            float spriteScale,
            bool useSpriteEffects = false,
            float verticalScale = 1f)
        {
            ArgumentNullException.ThrowIfNull(spriteSheetTexture);

            _spriteSheetTexture = spriteSheetTexture;
            _spriteScale = spriteScale;
            _verticalScale = verticalScale;
            _useSpriteEffects = useSpriteEffects;
        }

        public void Reset()
        {
            _currentAnimation = null;
            _frameIndex = 0;
            _frameTimer = 0;
        }

        public void Update(GameTime gameTime, SpriteAnimation animation)
        {
            ArgumentNullException.ThrowIfNull(animation);

            if (_currentAnimation != animation)
            {
                _currentAnimation = animation;
                _frameIndex = 0;
                _frameTimer = 0;
            }

            if (!animation.IsLooping && _frameIndex == animation.Frames.Count - 1)
            {
                _frameTimer = 0;
                return;
            }

            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _frameTimer = _frameTimer + elapsedSeconds;
            while (_frameTimer >= animation.FrameDuration)
            {
                _frameTimer = _frameTimer - animation.FrameDuration;
                _frameIndex = _frameIndex + 1;
                if (!animation.IsLooping && _frameIndex >= animation.Frames.Count - 1)
                {
                    _frameIndex = animation.Frames.Count - 1;
                    _frameTimer = 0;
                    break;
                }

                if (_frameIndex >= animation.Frames.Count)
                {
                    _frameIndex = 0;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle bounds, FacingDirection facingDirection, float rotation = 0f, bool rotateAroundCenter = false)
        {
            Draw(spriteBatch, bounds, facingDirection, Color.White, rotation, rotateAroundCenter);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle bounds, FacingDirection facingDirection, Color tint, float rotation = 0f, bool rotateAroundCenter = false)
        {
            if (_currentAnimation == null)
            {
                return;
            }

            SpriteFrame selectedFrame = _currentAnimation.Frames[_frameIndex];
            Rectangle sourceRectangle;
            SpriteEffects spriteEffects;

            if (_useSpriteEffects)
            {
                sourceRectangle = selectedFrame.LeftSource;
                spriteEffects = SpriteEffects.None;
                if (facingDirection == FacingDirection.Right)
                {
                    spriteEffects = SpriteEffects.FlipHorizontally;
                }
            }
            else
            {
                sourceRectangle = selectedFrame.GetSourceRectangle(facingDirection);
                spriteEffects = SpriteEffects.None;
            }

            Vector2 drawingOrigin = new Vector2(sourceRectangle.Width / 2f, sourceRectangle.Height);
            Vector2 drawingPosition = new Vector2(bounds.Center.X, bounds.Bottom);
            if (rotateAroundCenter)
            {
                drawingOrigin = new Vector2(sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);
                drawingPosition = new Vector2(bounds.Center.X, bounds.Center.Y);
            }

            Vector2 frameOffset = new Vector2(selectedFrame.OffsetX, selectedFrame.OffsetY) * _spriteScale;

            spriteBatch.Draw(
                _spriteSheetTexture,
                drawingPosition + frameOffset,
                sourceRectangle,
                tint,
                rotation,
                drawingOrigin,
                new Vector2(_spriteScale, _spriteScale * _verticalScale),
                spriteEffects,
                0);
        }
    }
}
