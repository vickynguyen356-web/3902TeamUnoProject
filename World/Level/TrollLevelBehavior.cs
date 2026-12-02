using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class TrollLevelBehavior
    {
        private const int TileSize = 48;
        private const float AccelerationPerSecond = 0.02f;
        private const float MaximumSpeedMultiplier = 1.5f;
        private const float SlowSpeedMultiplier = 0.55f;
        private const float PlatformApproachDistance = 192f;
        private const float PlatformTakeoffDistance = TileSize * 8f;
        private const float PlatformRetreatSpeed = 600f;
        private const float FlagApproachDistance = 192f;
        private const float FlagRetreatSpeed = 600f;

        private readonly Level _level;
        private readonly TrollSettings _settings;
        private readonly PlatformFerry _ferry;
        private readonly Dictionary<IBlock, float> _platformTravel = new Dictionary<IBlock, float>();
        private readonly Dictionary<IBlock, float> _platformDirections = new Dictionary<IBlock, float>();
        private readonly IBlock _riseTriggerPlatform;
        private readonly Dictionary<IBlock, float> _platformStartHeights = new Dictionary<IBlock, float>();
        private readonly Dictionary<IBlock, float> _bobDistances = new Dictionary<IBlock, float>();
        private readonly TrollPipeSuction _pipeSuction;
        private readonly IBlock _flagpole;
        private readonly IBlock _flag;
        private readonly IBlock _stubbornPlatform;
        private readonly float _stubbornPlatformStartY;
        private bool _stubbornPlatformArmed;
        private float _stubbornPlatformDirection = -1f;
        private Rectangle _playerPreviousBounds;
        private Rectangle _takeoffBounds;
        private bool _jumpInProgress;
        private float _movingSeconds;
        private bool _gravityJumpSeen;
        private bool _gravityFlipped;
        private bool _upperGravityTrap;
        private bool _playerWasGrounded;
        private int _flagRetreats;
        private float? _flagRetreatTargetX;

        public TrollLevelBehavior(Level level)
        {
            _level = level;
            _settings = level.Definition.Trolls;
            if (!_settings.Enabled)
            {
                return;
            }

            _ferry = new PlatformFerry(level.Blocks, _settings);
            List<IBlock> automaticPipes = new List<IBlock>();
            foreach (IBlock block in level.Blocks)
            {
                Point tile = new Point((int)block.Position.X / TileSize, (int)block.Position.Y / TileSize);
                if (block.Type == BlockType.Platform
                    && _settings.RiseTriggerPlatform != Point.Zero
                    && tile == _settings.RiseTriggerPlatform)
                {
                    _riseTriggerPlatform = block;
                }
                if (block.Type == BlockType.Platform
                    && _settings.StubbornPlatform != Point.Zero
                    && tile == _settings.StubbornPlatform)
                {
                    _stubbornPlatform = block;
                    _stubbornPlatformStartY = block.Position.Y;
                }
                else if (block.Type == BlockType.Platform && ContainsTile(_settings.RetreatingPlatforms, tile))
                {
                    _platformTravel.Add(block, 0f);
                }
                else if (block.Type == BlockType.Platform && ContainsTile(_settings.RisingPlatforms, tile))
                {
                    _platformStartHeights.Add(block, block.Position.Y);
                }
                else if (block.Type == BlockType.Pipe && ContainsTile(_settings.AutomaticPipes, tile))
                {
                    automaticPipes.Add(block);
                }
                else if (block.Type == BlockType.FlagPole && _flagpole == null)
                {
                    _flagpole = block;
                }
            }

            if (_flagpole != null)
            {
                foreach (IBlock block in level.Blocks)
                {
                    if (block.Type == BlockType.Flag
                        && (_flag == null
                            || Math.Abs(block.Position.X - _flagpole.Position.X)
                                < Math.Abs(_flag.Position.X - _flagpole.Position.X)))
                    {
                        _flag = block;
                    }
                }
            }
            _pipeSuction = new TrollPipeSuction(automaticPipes, _flagpole, _settings.FlagSuction);
        }

        // Called before Mario moves so platform triggers know where he jumped from
        public void ApplyMovement(MarioPlayer player, float elapsedSeconds, bool deepFryActive)
        {
            _playerWasGrounded = player.IsGrounded;
            _playerPreviousBounds = player.Bounds;
            if (_playerWasGrounded)
            {
                _takeoffBounds = player.Bounds;
                _jumpInProgress = false;
            }
            else if (player.Velocity.Y < 0f)
            {
                _jumpInProgress = true;
            }
            if (!_settings.Enabled)
            {
                player.SetMovementEffects(1f, false);
                return;
            }

            if (deepFryActive && Math.Abs(player.Velocity.X) > 1f)
            {
                _movingSeconds += elapsedSeconds;
            }

            float speedMultiplier = Math.Min(MaximumSpeedMultiplier, 1f + _movingSeconds * AccelerationPerSecond);
            int playerColumn = player.Bounds.Center.X / TileSize;
            if (IsInZone(playerColumn, _settings.SlowZone))
            {
                speedMultiplier *= SlowSpeedMultiplier;
            }

            bool flipThisFrame = false;
            float fallingSpeed = player.Velocity.Y;
            bool inGravityZone = IsInZone(playerColumn, _settings.GravityZone);
            if (inGravityZone && _settings.GravityCeilingRow > 0 && !player.IsChangingForm
                && player.Bounds.Bottom <= _settings.GravityCeilingRow * TileSize)
            {
                _upperGravityTrap = true;
            }

            if (_upperGravityTrap)
            {
                _gravityFlipped = true;
            }
            else if (!inGravityZone)
            {
                _gravityJumpSeen = false;
                _gravityFlipped = false;
            }
            else if (!_gravityFlipped)
            {
                if (!player.IsGrounded && fallingSpeed < 0f)
                {
                    _gravityJumpSeen = true;
                }
                if (_gravityJumpSeen && fallingSpeed > 0f && !player.IsChangingForm
                    && player.Bounds.Bottom >= _level.Definition.Height - TileSize)
                {
                    _gravityFlipped = true;
                    flipThisFrame = true;
                }
            }
            player.SetMovementEffects(speedMultiplier, _gravityFlipped);
            if (flipThisFrame)
            {
                Vector2 velocity = player.Velocity;
                velocity.Y = -fallingSpeed;
                player.ApplyMotion(player.Position, velocity, isGrounded: false);
            }
        }

        // Move the blocks before Level carries Mario and checks collisions
        public void UpdateObjects(MarioPlayer player, float elapsedSeconds)
        {
            if (!_settings.Enabled || player.IsDead || player.IsChangingForm || player.IsSlidingOnFlagpole)
            {
                return;
            }

            MoveRetreatingPlatforms(player, elapsedSeconds);
            MoveBobbingPlatforms(player, elapsedSeconds);
            MoveStubbornPlatform(player, elapsedSeconds);
            bool firstDeparture = _ferry.Update(player, _playerPreviousBounds, _playerWasGrounded, elapsedSeconds);
            if (firstDeparture && _settings.FerryLakitu != Point.Zero)
            {
                Vector2 position = new Vector2(_settings.FerryLakitu.X * TileSize, _settings.FerryLakitu.Y * TileSize);
                IEnemy enemy = EnemyFactory.Create(EnemyTypes.Lakitu, position);
                if (enemy is Lakitu lakitu)
                {
                    lakitu.SetThrowInterval(1.25f);
                }
                _level.AddEnemy(enemy);
            }
            _pipeSuction.Update(player, elapsedSeconds);
            MoveFlagpole(player, elapsedSeconds);
        }

        private void MoveStubbornPlatform(MarioPlayer player, float elapsedSeconds)
        {
            if (_stubbornPlatform == null || _stubbornPlatform.IsDeleted)
            {
                return;
            }

            Rectangle platformBounds = _stubbornPlatform.PreviousBounds;
            Rectangle playerBounds = player.Bounds;
            bool wasStanding = _playerWasGrounded
                && Math.Abs(_playerPreviousBounds.Bottom - platformBounds.Top) <= 2;
            bool landing = _playerPreviousBounds.Bottom <= platformBounds.Top
                && playerBounds.Bottom >= platformBounds.Top;
            bool onPlatform = !player.IsGravityReversed && player.Velocity.Y >= 0f
                && playerBounds.Right > platformBounds.Left
                && playerBounds.Left < platformBounds.Right
                && (wasStanding || landing);
            if (onPlatform)
            {
                _stubbornPlatformArmed = true;
                return;
            }
            if (!_stubbornPlatformArmed)
            {
                return;
            }

            const float LiftSpeed = 96f;
            float upperStop = Math.Max(0f, _stubbornPlatformStartY - TileSize * 3);
            Vector2 position = _stubbornPlatform.Position;
            position.Y += _stubbornPlatformDirection * LiftSpeed * elapsedSeconds;
            if (position.Y <= upperStop)
            {
                position.Y = upperStop;
                _stubbornPlatformDirection = 1f;
            }
            else if (position.Y >= _stubbornPlatformStartY)
            {
                position.Y = _stubbornPlatformStartY;
                _stubbornPlatformDirection = -1f;
            }
            _stubbornPlatform.MoveTo(position);
        }

        private void MoveRetreatingPlatforms(MarioPlayer player, float elapsedSeconds)
        {
            float maximumTravel = _settings.PlatformRetreatTiles * TileSize;
            foreach (IBlock block in _level.Blocks)
            {
                float traveled;
                if (!_platformTravel.TryGetValue(block, out traveled) || block.IsDeleted || traveled >= maximumTravel)
                {
                    continue;
                }

                float direction;
                if (!_platformDirections.TryGetValue(block, out direction))
                {
                    direction = GetPlatformJumpDirection(player, block);
                    if (direction == 0f)
                    {
                        continue;
                    }
                    _platformDirections.Add(block, direction);
                }

                float distance = Math.Min(PlatformRetreatSpeed * elapsedSeconds, maximumTravel - traveled);
                float nextX = Math.Clamp(block.Position.X + direction * distance,
                    0f, _level.Definition.Width - block.Width);
                _platformTravel[block] = traveled + distance;
                block.MoveTo(new Vector2(nextX, block.Position.Y));
            }
        }

        private void MoveBobbingPlatforms(MarioPlayer player, float elapsedSeconds)
        {
            const float BobSpeed = 240f;
            foreach (KeyValuePair<IBlock, float> start in _platformStartHeights)
            {
                IBlock platform = start.Key;
                if (platform.IsDeleted)
                {
                    continue;
                }
                float distanceAlongCycle;
                if (!_bobDistances.TryGetValue(platform, out distanceAlongCycle) && !ShouldStartBobbing(player, platform))
                {
                    continue;
                }

                float roundTrip = 2 * TileSize;
                distanceAlongCycle = (distanceAlongCycle + BobSpeed * elapsedSeconds) % roundTrip;
                _bobDistances[platform] = distanceAlongCycle;
                float heightAboveStart = Math.Min(distanceAlongCycle, roundTrip - distanceAlongCycle);
                platform.MoveTo(new Vector2(platform.Position.X, start.Value - heightAboveStart));
            }
        }

        private bool ShouldStartBobbing(MarioPlayer player, IBlock platform)
        {
            if (_settings.RiseTriggerPlatform == Point.Zero)
            {
                return GetPlatformJumpDirection(player, platform) != 0f;
            }
            if (_riseTriggerPlatform == null || _riseTriggerPlatform.IsDeleted || player.IsGravityReversed)
            {
                return false;
            }

            Rectangle sourceBounds = _riseTriggerPlatform.PreviousBounds;
            Rectangle playerBounds = player.Bounds;
            bool approachedFromPlatform = (_playerWasGrounded || _jumpInProgress)
                && Math.Abs(_takeoffBounds.Bottom - sourceBounds.Top) <= 2
                && _takeoffBounds.Right > sourceBounds.Left
                && _takeoffBounds.Left < sourceBounds.Right;
            bool landing = player.Velocity.Y >= 0f
                && _playerPreviousBounds.Bottom <= sourceBounds.Top
                && playerBounds.Bottom >= sourceBounds.Top;
            return playerBounds.Right >= sourceBounds.Right - TileSize
                && (approachedFromPlatform || (landing && playerBounds.Left < sourceBounds.Right));
        }

        private float GetPlatformJumpDirection(MarioPlayer player, IBlock platform)
        {
            if (!_jumpInProgress || _takeoffBounds.Width == 0
                || _playerWasGrounded || player.IsGravityReversed || player.Velocity.Y < -500f
                || player.Bounds.Bottom > platform.Bounds.Top + TileSize
                || Math.Abs(platform.Bounds.Top - player.Bounds.Bottom) > PlatformApproachDistance)
            {
                return 0f;
            }

            float horizontalGap = platform.Bounds.Left - player.Bounds.Right;
            float takeoffGap = platform.Bounds.Left - _takeoffBounds.Right;
            if (player.Velocity.X > 0f && player.Bounds.Left < platform.Bounds.Right
                && horizontalGap <= PlatformApproachDistance
                && takeoffGap >= 0f && takeoffGap <= PlatformTakeoffDistance)
            {
                return 1f;
            }

            horizontalGap = player.Bounds.Left - platform.Bounds.Right;
            takeoffGap = _takeoffBounds.Left - platform.Bounds.Right;
            if (player.Velocity.X < 0f && player.Bounds.Right > platform.Bounds.Left
                && horizontalGap <= PlatformApproachDistance
                && takeoffGap >= 0f && takeoffGap <= PlatformTakeoffDistance)
            {
                return -1f;
            }

            return 0f;
        }

        private void MoveFlagpole(MarioPlayer player, float elapsedSeconds)
        {
            if (_flagpole == null || _flagpole.IsDeleted)
            {
                return;
            }

            if (_flagRetreatTargetX.HasValue)
            {
                UpdateFlagRetreat(elapsedSeconds);
                return;
            }

            if (!_settings.FlagSuction && _settings.FlagRetreatCount > 0)
            {
                foreach (EnemySpawnDefinition enemy in _level.Definition.Enemies)
                {
                    if (enemy.Type is not BowserEnemyType)
                    {
                        continue;
                    }
                    if (player.Bounds.Right >= enemy.Position.X - TileSize * 4)
                    {
                        _flagpole.MarkDeleted();
                        if (_flag != null)
                        {
                            _flag.MarkDeleted();
                        }
                        return;
                    }
                    break;
                }
            }

            if (_flagRetreats >= _settings.FlagRetreatCount
                || _settings.FlagRetreatTiles <= 0 || player.IsGravityReversed)
            {
                return;
            }

            float distanceToFlag = _flagpole.Bounds.Left - player.Bounds.Right;
            if (distanceToFlag < 0f || distanceToFlag > FlagApproachDistance
                || player.Bounds.Top >= _flagpole.Bounds.Bottom
                || player.Bounds.Bottom <= _flagpole.Bounds.Top)
            {
                return;
            }

            float distance = Math.Min(_settings.FlagRetreatTiles * TileSize,
                _level.Definition.Width - TileSize * 4 - _flagpole.Bounds.Right);
            if (distance <= 0f)
            {
                return;
            }

            _flagRetreatTargetX = _flagpole.Position.X + distance;
            _flagRetreats++;
            SpawnFlagEnemies(player, _flagpole.Bounds.Left + distance);
            UpdateFlagRetreat(elapsedSeconds);
        }

        private void UpdateFlagRetreat(float elapsedSeconds)
        {
            float distance = Math.Min(FlagRetreatSpeed * elapsedSeconds,
                _flagRetreatTargetX.Value - _flagpole.Position.X);
            _flagpole.MoveTo(_flagpole.Position + new Vector2(distance, 0f));
            if (_flag != null && !_flag.IsDeleted)
            {
                _flag.MoveTo(_flag.Position + new Vector2(distance, 0f));
            }
            if (_flagpole.Position.X >= _flagRetreatTargetX.Value)
            {
                _flagRetreatTargetX = null;
            }
        }

        private void SpawnFlagEnemies(MarioPlayer player, float destinationX)
        {
            float enemyGap = (destinationX - player.Bounds.Right) / 3f;
            for (int index = 1; index <= 2; index++)
            {
                Vector2 position = new Vector2(player.Bounds.Right + enemyGap * index,
                    _flagpole.Bounds.Bottom - Goomba.GoombaHeight);
                IEnemy enemy = EnemyFactory.Create(EnemyTypes.Goomba, position);
                bool blocked = false;
                foreach (IBlock block in _level.Blocks)
                {
                    if (block.BlocksEnemyMovement && block.Bounds.Intersects(enemy.Bounds))
                    {
                        blocked = true;
                        break;
                    }
                }
                if (!blocked)
                {
                    _level.AddEnemy(enemy);
                }
            }
        }

        private static bool ContainsTile(IReadOnlyList<Point> tiles, Point tile)
        {
            foreach (Point candidate in tiles)
            {
                if (candidate == tile)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsInZone(int column, Point zone)
        {
            return column >= zone.X && column < zone.Y;
        }
    }
}
