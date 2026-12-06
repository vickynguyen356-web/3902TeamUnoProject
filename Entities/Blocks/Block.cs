using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.Audio;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Entities.Blocks
{
    internal class Block : IBlock
    {
        private const int DefaultWidth = 48;
        private const int DefaultHeight = 48;
        private const float VineGrowthIntervalSeconds = 0.3f;
        private const float BreakAnimationDurationSeconds = 0.55f;
        private const float BumpAnimationDurationSeconds = 0.2f;
        private const float BumpHeight = 8f;
        private const float DebrisGravity = 720f;
        private const float FlagMovementSpeed = 180f;
        private readonly BlockRenderer _renderer;
        private BlockSprite _sprite;
        private IBlockType _type;
        private bool _isDeleted;
        private bool _isBreaking;
        private float _breakAnimationElapsed;
        private bool _isBumping;
        private float _bumpElapsed;
        private float _bumpOffsetY;
        private readonly Vector2[] _debrisPositions = new Vector2[4];
        private readonly Vector2[] _debrisVelocities =
        {
            new Vector2(-150f, -260f),
            new Vector2(150f, -320f),
            new Vector2(-120f, -100f),
            new Vector2(120f, -160f)
        };
        private Vector2 _position;
        private Vector2 _previousPosition;
        private readonly int _width;
        private int _height;
        private readonly MovingPlatformSpawnDefinition _movingPlatform;
        private readonly VineSpawnDefinition _vineSpawn;
        private readonly int? _tileId;
        private readonly int? _usedTileId;
        private readonly bool _isPlatformLevel;
        private bool _platformLevelContact;
        private bool _isFlagMoving;
        private float _flagTargetY;
        private string _movingPlatformDirection;
        private bool _gravityPlatformActivated;
        private float _gravityPlatformVelocity;
        private float _vineGrowthElapsed;
        private int _targetVineHeight;
        private bool _isVineGrowing;
        private bool _vineTravelRequested;
        private readonly ItemType? _contents;
        private ItemType? _pendingItem;
        private bool _isTravelRequested;
        private readonly string _destinationArea;
        private readonly string _destinationSpawn;
        private readonly Vector2? _destinationPosition;
        private readonly string _entryDirection;
        private readonly string _exitDirection;
        private readonly Vector2? _destinationCameraPosition;
        private readonly bool _freezeCamera;
        private readonly Color? _destinationBackgroundColor;
        private readonly bool? _destinationIsUnderwater;
        private readonly string _destinationMusicTrack;
        private readonly bool _isUnderground;
        private readonly bool _isUnderwater;
        private readonly bool _isTopBrick;

        public IBlockType Type
        {
            get
            {
                return _type;
            }
            private set
            {
                _type = value;
            }
        }

        public Vector2 Position
        {
            get
            {
                return _position;
            }
        }

        public int Width
        {
            get
            {
                return _width;
            }
        }

        public int Height
        {
            get
            {
                return _height;
            }
        }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle((int)Position.X, (int)Position.Y, Width, Height);
            }
        }

        public Rectangle PreviousBounds
        {
            get
            {
                return new Rectangle(
                    (int)_previousPosition.X,
                    (int)_previousPosition.Y,
                    Width,
                    Height);
            }
        }

        public Vector2 MovementDelta
        {
            get
            {
                return Position - _previousPosition;
            }
        }

        public virtual bool SupportsEnemies
        {
            get
            {
                return !IsDeleted && Type != BlockType.Empty && Type != BlockType.Invisible
                    && Type != BlockType.Vine && Type != BlockType.FlagPole && Type != BlockType.Flag;
            }
        }

        public virtual bool BlocksEnemyMovement
        {
            get { return SupportsEnemies && Type != BlockType.Platform; }
        }

        public bool IsDeleted
        {
            get
            {
                return _isDeleted;
            }
        }

        public bool IsUnderground
        {
            get
            {
                return _isUnderground;
            }
        }

        public int? TileId
        {
            get
            {
                return _tileId;
            }
        }

        public bool IsRemovalReady
        {
            get
            {
                return _isDeleted && (!_isBreaking
                    || _breakAnimationElapsed >= BreakAnimationDurationSeconds);
            }
        }

        public string DestinationArea
        {
            get
            {
                return _destinationArea;
            }
        }

        public string DestinationSpawn
        {
            get
            {
                return _destinationSpawn;
            }
        }

        public Vector2? DestinationPosition
        {
            get
            {
                return _destinationPosition;
            }
        }

        public string EntryDirection
        {
            get
            {
                return _entryDirection;
            }
        }

        public string ExitDirection
        {
            get
            {
                return _exitDirection;
            }
        }

        public Vector2? DestinationCameraPosition
        {
            get
            {
                return _destinationCameraPosition;
            }
        }

        public bool FreezeCamera
        {
            get
            {
                return _freezeCamera;
            }
        }

        public Color? DestinationBackgroundColor
        {
            get
            {
                return _destinationBackgroundColor;
            }
        }

        public bool? DestinationIsUnderwater
        {
            get
            {
                return _destinationIsUnderwater;
            }
        }

        public string DestinationMusicTrack
        {
            get
            {
                return _destinationMusicTrack;
            }
        }

        public bool IsTravelRequested
        {
            get
            {
                return _isTravelRequested;
            }
            private set
            {
                _isTravelRequested = value;
            }
        }

        public Block(
            Vector2 position,
            IBlockType type,
            int width = DefaultWidth,
            int height = DefaultHeight,
            ItemType? contents = null,
            string destinationArea = null,
            string destinationSpawn = null,
            Vector2? destinationPosition = null,
            string entryDirection = null,
            Vector2? destinationCameraPosition = null,
            bool freezeCamera = false,
            bool isUnderground = false,
            bool isTopBrick = false,
            bool isHorizontalPipeAttachment = false,
            string exitDirection = null,
            Color? destinationBackgroundColor = null,
            bool? destinationIsUnderwater = null,
            string destinationMusicTrack = null,
            MovingPlatformSpawnDefinition movingPlatform = null,
            bool isPlatformLevel = false,
            VineSpawnDefinition vineSpawn = null,
            int? tileId = null,
            int? usedTileId = null,
            bool isUnderwater = false)
        {
            _position = movingPlatform != null && movingPlatform.ShiftByHalfPixel
                ? new Vector2(position.X + 0.5f, position.Y)
                : position;
            _previousPosition = _position;
            Type = type;
            _width = width;
            _height = height;
            _movingPlatform = movingPlatform;
            _vineSpawn = vineSpawn;
            _tileId = tileId;
            _usedTileId = usedTileId;
            _isPlatformLevel = isPlatformLevel;
            _movingPlatformDirection = movingPlatform == null ? null : movingPlatform.Direction;
            _contents = contents;
            if (_contents == null && type == BlockType.Question)
            {
                _contents = ItemType.BlockCoin;
            }

            if (type == BlockType.Vine && vineSpawn != null)
            {
                _targetVineHeight = Math.Max(
                    height,
                    (int)(position.Y + height - vineSpawn.DestinationPosition.Y));
                _isVineGrowing = _targetVineHeight > _height;
            }

            _destinationArea = destinationArea;
            _destinationSpawn = destinationSpawn;
            _destinationPosition = destinationPosition;
            _entryDirection = entryDirection;
            _exitDirection = exitDirection;
            _destinationCameraPosition = destinationCameraPosition;
            _freezeCamera = freezeCamera;
            _destinationBackgroundColor = destinationBackgroundColor;
            _destinationIsUnderwater = destinationIsUnderwater;
            _destinationMusicTrack = destinationMusicTrack;
            _isUnderground = isUnderground;
            _isUnderwater = isUnderwater;
            _isTopBrick = isTopBrick;
            _renderer = new BlockRenderer(
                isUnderground,
                isUnderwater,
                isTopBrick,
                isHorizontalPipeAttachment,
                isPlatformLevel,
                tileId,
                usedTileId);
            _sprite = type.CreateSprite(isUnderground, isTopBrick, isUnderwater);
        }

        public void Update(GameTime gameTime)
        {
            _previousPosition = _position;
            if (_isBreaking)
            {
                float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
                float remainingSeconds = BreakAnimationDurationSeconds - _breakAnimationElapsed;
                float animationStep = Math.Min(Math.Max(0, elapsedSeconds), remainingSeconds);
                _breakAnimationElapsed += animationStep;
                for (int index = 0; index < _debrisPositions.Length; index++)
                {
                    _debrisPositions[index] += _debrisVelocities[index] * animationStep;
                    _debrisVelocities[index] += new Vector2(0, DebrisGravity * animationStep);
                }

                return;
            }

            _sprite.Update(gameTime);
            UpdateBump(gameTime);
            UpdateMovingPlatform(gameTime);
            UpdateVineGrowth(gameTime);
        }

        private void UpdateBump(GameTime gameTime)
        {
            if (!_isBumping)
            {
                return;
            }

            _bumpElapsed += Math.Max(0f, (float)gameTime.ElapsedGameTime.TotalSeconds);
            float progress = Math.Min(1f, _bumpElapsed / BumpAnimationDurationSeconds);
            _bumpOffsetY = -BumpHeight * (float)Math.Sin(progress * Math.PI);
            if (progress >= 1f)
            {
                _isBumping = false;
                _bumpOffsetY = 0f;
            }
        }

        private void UpdateVineGrowth(GameTime gameTime)
        {
            if (!_isVineGrowing)
            {
                return;
            }

            _vineGrowthElapsed += Math.Max(0f, (float)gameTime.ElapsedGameTime.TotalSeconds);
            while (_vineGrowthElapsed >= VineGrowthIntervalSeconds && _height < _targetVineHeight)
            {
                _vineGrowthElapsed -= VineGrowthIntervalSeconds;
                int growth = Math.Min(DefaultHeight, _targetVineHeight - _height);
                _height += growth;
                _position.Y -= growth;
            }

            _isVineGrowing = _height < _targetVineHeight;
        }

        private void UpdateMovingPlatform(GameTime gameTime)
        {
            if (_movingPlatform == null)
            {
                return;
            }

            float elapsedSeconds = Math.Max(0f, (float)gameTime.ElapsedGameTime.TotalSeconds);
            if (string.Equals(
                _movingPlatform.MotionType,
                "GRAVITY",
                StringComparison.OrdinalIgnoreCase))
            {
                if (_gravityPlatformActivated && elapsedSeconds > 0f)
                {
                    _gravityPlatformVelocity += 540f * elapsedSeconds;
                    _position.Y += _gravityPlatformVelocity * elapsedSeconds;
                }

                return;
            }

            bool isHorizontal = string.Equals(_movingPlatformDirection, "LEFT", StringComparison.OrdinalIgnoreCase)
                || string.Equals(_movingPlatformDirection, "RIGHT", StringComparison.OrdinalIgnoreCase);
            bool isPositiveDirection = string.Equals(
                _movingPlatformDirection,
                "RIGHT",
                StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    _movingPlatformDirection,
                    "DOWN",
                    StringComparison.OrdinalIgnoreCase);
            bool isNegativeDirection = string.Equals(
                _movingPlatformDirection,
                "LEFT",
                StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    _movingPlatformDirection,
                    "UP",
                    StringComparison.OrdinalIgnoreCase);
            if (!isPositiveDirection && !isNegativeDirection)
            {
                return;
            }

            if (elapsedSeconds == 0f)
            {
                return;
            }

            float minimum = _movingPlatform.MinimumPoint * DefaultWidth;
            float maximum = (_movingPlatform.MaximumPoint + 1) * DefaultWidth;
            float position = isHorizontal ? Position.X : Position.Y;
            float extent = isHorizontal ? Width : Height;
            bool isBackAndForth = string.Equals(
                _movingPlatform.MotionType,
                "BACK_AND_FORTH",
                StringComparison.OrdinalIgnoreCase);
            bool isRepeated = string.Equals(
                _movingPlatform.MotionType,
                "ONE_DIRECTION_REPEATED",
                StringComparison.OrdinalIgnoreCase);
            if (!isBackAndForth && !isRepeated
                && !string.Equals(
                    _movingPlatform.MotionType,
                    "ONE_DIRECTION_CONTINUOUS",
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (isBackAndForth)
            {
                bool atLimit = isPositiveDirection
                    ? position + extent >= maximum
                    : position <= minimum;
                if (atLimit)
                {
                    _movingPlatformDirection = isHorizontal
                        ? (isPositiveDirection ? "LEFT" : "RIGHT")
                        : (isPositiveDirection ? "UP" : "DOWN");
                    isPositiveDirection = !isPositiveDirection;
                }
            }

            float direction = isPositiveDirection ? 1f : -1f;
            float nextPosition = position + direction * 180f * elapsedSeconds;
            if (isRepeated)
            {
                if (isPositiveDirection && nextPosition > maximum)
                {
                    nextPosition = minimum;
                }
                else if (!isPositiveDirection && nextPosition < minimum)
                {
                    nextPosition = maximum;
                }
            }

            _position = isHorizontal
                ? new Vector2(nextPosition, Position.Y)
                : new Vector2(Position.X, nextPosition);
        }

        public void ActivateMovingPlatform()
        {
            if (_isPlatformLevel)
            {
                _platformLevelContact = true;
            }

            if (_movingPlatform != null
                && string.Equals(
                    _movingPlatform.MotionType,
                    "GRAVITY",
                    StringComparison.OrdinalIgnoreCase))
            {
                _gravityPlatformActivated = true;
            }
        }

        public bool ConsumePlatformLevelContact()
        {
            bool wasContacted = _platformLevelContact;
            _platformLevelContact = false;
            return wasContacted;
        }

        public void MoveTo(Vector2 position)
        {
            _position = position;
        }

        public void BeginFlagpoleDescent(float poleBottom)
        {
            _flagTargetY = poleBottom - Height;
            _isFlagMoving = Position.Y < _flagTargetY;
            if (!_isFlagMoving)
            {
                _position = new Vector2(Position.X, _flagTargetY);
            }
        }

        public void UpdateFlagpoleDescent(float elapsedSeconds)
        {
            if (!_isFlagMoving)
            {
                return;
            }

            float nextY = Position.Y + FlagMovementSpeed * Math.Max(0f, elapsedSeconds);
            if (nextY >= _flagTargetY)
            {
                nextY = _flagTargetY;
                _isFlagMoving = false;
            }

            _position = new Vector2(Position.X, nextY);
        }

        public void RequestTravel()
        {
            IsTravelRequested = true;
        }

        public void ClearTravelRequest()
        {
            IsTravelRequested = false;
        }

        public void MarkDeleted()
        {
            _isDeleted = true;
        }

        public bool RequestVineTravel(Rectangle playerBounds, bool isClimbing)
        {
            if (_vineSpawn == null || _isVineGrowing || _vineTravelRequested
                || !isClimbing || playerBounds.Top > Bounds.Top)
            {
                return false;
            }

            _vineTravelRequested = true;
            return true;
        }

        public VineSpawnDefinition ConsumeVineTravelRequest()
        {
            if (!_vineTravelRequested)
            {
                return null;
            }

            _vineTravelRequested = false;
            return _vineSpawn;
        }

        public ItemType? CollectItem()
        {
            ItemType? item = _pendingItem;
            _pendingItem = null;
            return item;
        }

        public void HitFromBelow(bool canBreak, bool isSmall = false)
        {
            bool hitBrick = Type == BlockType.Brick;
            BlockHitResult hit = Type.HitFromBelow(_contents, canBreak, isSmall);
            if (hitBrick && isSmall && !hit.BreakBlock)
            {
                _isBumping = true;
                _bumpElapsed = 0f;
                _bumpOffsetY = 0f;
            }

            if (hit.SoundEffect != null)
            {
                SoundPlayer.Play(hit.SoundEffect);
            }

            if (hit.NextType != null)
            {
                Type = hit.NextType;
                _sprite = Type.CreateSprite(_isUnderground, _isTopBrick, _isUnderwater);
            }

            if (hit.NextType != null || hit.BreakBlock)
            {
                _pendingItem = hit.PendingItem;
            }

            if (hit.BreakBlock)
            {
                _isDeleted = true;
                _isBreaking = true;
                int fragmentWidth = Width / 2;
                int fragmentHeight = Height / 2;
                for (int index = 0; index < _debrisPositions.Length; index++)
                {
                    int column = index % 2;
                    int row = index / 2;
                    _debrisPositions[index] = new Vector2(
                        Position.X + column * fragmentWidth,
                        Position.Y + row * fragmentHeight);
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D blockTexture, Texture2D tileSheetTexture = null)
        {
            Rectangle drawBounds = Bounds;
            drawBounds.Y += (int)Math.Round(_bumpOffsetY);
            _renderer.Draw(
                spriteBatch,
                blockTexture,
                tileSheetTexture,
                Type,
                _sprite,
                drawBounds,
                Height,
                _isBreaking,
                _breakAnimationElapsed,
                _debrisPositions);
        }
    }
}
