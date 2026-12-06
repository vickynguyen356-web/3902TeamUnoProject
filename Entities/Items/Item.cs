// abstract base class that provides shared functionality for items
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal abstract class Item : IItem, ICollidable
    //class that implements interface
    // follows contract defined by IItem interface
    // items inherit from this class and provide their own item type
    {
        protected const float MaximumElapsedSeconds = 1f / 30f;
        private const float BlockEmergenceDurationSeconds = 0.6f;
        private const float ThrowGravity = 1500f;

        // stores sprite and animation used to display the item
        // readonly = field can be assigned during construction but cannot be reassigned after
        private readonly ISprite _sprite;
        private readonly SpriteAnimation _animation;
        //stores item's scaled dimensions
        private readonly int _width;
        private readonly int _height;
        // stores item's current position
        // not readonly because moving items need to change it
        private Vector2 _position;
        private bool _isExpired;
        private Vector2 _blockEmergenceStart;
        private Vector2 _blockEmergenceEnd;
        private Vector2 _blockEmergenceVelocity;
        private float _blockEmergenceElapsed;
        private float _groundSpeedAfterThrow;
        protected Vector2 Velocity;
        protected virtual Color TintColor => Color.White;

        internal int PreviousBottom { get; set; }

        internal bool IsBeingThrown { get; private set; }

        private bool HasMovingPickupPhysics
        {
            get { return this is Mushroom or FireFlowerMushroom or OneUpMushroom or Star; }
        }

        internal bool CollidesWithBlocks
        {
            get { return HasMovingPickupPhysics || IsBeingThrown; }
        }

        public Vector2 CurrentVelocity
        {
            get
            {
                return Velocity;
            }
        }

        // this class can change the position.
        public Vector2 Position
        {
            get
            {
                return _position;
            }
            protected set
            {
                _position = value;
            }
        }

        // provides item width
        public int Width
        {
            get
            {
                return _width;
            }
        }

        // provides item height
        public int Height
        {
            get
            {
                return _height;
            }
        }

        public bool IsExpired
        {
            get
            {
                return _isExpired;
            }
            protected set
            {
                _isExpired = value;
            }
        }

        public bool IsEmergingFromBlock { get; private set; }

        // used for drawing and collisions
        public Rectangle Bounds
        {
            get
            {
                // turning item's position into a rectangle
                return new Rectangle(
                    (int)Position.X, (int)Position.Y, Width, Height);
            }
        }

        protected Item(Vector2 position, ISprite sprite, SpriteAnimation animation)
        {
            // sprite is required to display the item
            ArgumentNullException.ThrowIfNull(sprite);
            // animation is required to update the sprite
            ArgumentNullException.ThrowIfNull(animation);

            _sprite = sprite;
            _animation = animation;
            // place the item at its starting position
            Position = position;

            // use first animation frame to calculate item's dimensions after applying the sprite scale
            // used displayed size = original size × scale
            Rectangle frame = animation.Frames[0].LeftSource;
            _width = (int)(frame.Width * ItemSpriteFactory.SpriteScale);
            _height = (int)(frame.Height * ItemSpriteFactory.SpriteScale);
            // set up sprite with its animation
            _sprite.Update(new GameTime(), _animation);
        }

        public void ApplyMotion(Vector2 position, Vector2 velocity)
        {
            Position = position;
            Velocity = velocity;
        }

        internal void Throw(Vector2 velocity)
        {
            IsBeingThrown = true;
            PreviousBottom = Bounds.Bottom;
            _groundSpeedAfterThrow = Math.Abs(Velocity.X);
            Velocity = velocity;
        }

        internal void Land(Vector2 position)
        {
            if (IsBeingThrown)
            {
                Velocity.X = Math.Sign(Velocity.X) * _groundSpeedAfterThrow;
                IsBeingThrown = false;
            }

            Position = position;
            Velocity.Y = this is Star ? -Star.BounceSpeed : 0f;
        }

        public void StartEmergingFromBlock(Rectangle blockBounds)
        {
            _blockEmergenceStart = new Vector2(
                blockBounds.Center.X - Width / 2f,
                blockBounds.Top);
            _blockEmergenceEnd = new Vector2(
                _blockEmergenceStart.X,
                blockBounds.Top - Height);
            _blockEmergenceVelocity = Velocity;
            _blockEmergenceElapsed = 0f;
            IsEmergingFromBlock = true;
            Position = _blockEmergenceStart;
            Velocity = Vector2.Zero;
        }

        public void Expire()
        {
            IsExpired = true;
        }

        protected bool UpdateEmergence(GameTime gameTime)
        {
            if (!IsEmergingFromBlock)
            {
                return false;
            }

            float elapsedSeconds = Math.Min(
                Math.Max(0f, (float)gameTime.ElapsedGameTime.TotalSeconds),
                MaximumElapsedSeconds);
            _blockEmergenceElapsed = Math.Min(
                BlockEmergenceDurationSeconds,
                _blockEmergenceElapsed + elapsedSeconds);
            float progress = _blockEmergenceElapsed / BlockEmergenceDurationSeconds;
            Position = Vector2.Lerp(_blockEmergenceStart, _blockEmergenceEnd, progress);
            if (progress >= 1f)
            {
                IsEmergingFromBlock = false;
                Velocity = _blockEmergenceVelocity;
            }

            _sprite.Update(gameTime, _animation);
            return true;
        }

        // update the sprite using the item's animation
        public virtual void Update(GameTime gameTime)
        {
            if (UpdateEmergence(gameTime))
            {
                return;
            }

            if (IsBeingThrown && !HasMovingPickupPhysics)
            {
                float elapsedSeconds = Math.Clamp(
                    (float)gameTime.ElapsedGameTime.TotalSeconds, 0f, MaximumElapsedSeconds);
                Velocity.Y += ThrowGravity * elapsedSeconds;
                Position += Velocity * elapsedSeconds;
            }

            _sprite.Update(gameTime, _animation);
        }

        // draws the sprite inside the item's bounds
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (IsExpired)
            {
                return;
            }

            _sprite.Draw(spriteBatch, Bounds, FacingDirection.Left, TintColor);
        }
    }
}
