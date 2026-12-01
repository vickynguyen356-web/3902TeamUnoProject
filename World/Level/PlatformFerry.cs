using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class PlatformFerry
    {
        private const int TileSize = 48;
        private const float ReturnSpeed = 96f;
        private readonly Dictionary<IBlock, Vector2> _platformStarts = new Dictionary<IBlock, Vector2>();
        private readonly float _distanceLimit;
        private readonly float _speed;
        private float _distance;
        private FerryState _state = FerryState.Waiting;
        private bool _hasDeparted;

        private enum FerryState
        {
            Waiting,
            Travelling,
            Returning
        }

        public PlatformFerry(IReadOnlyList<IBlock> blocks, TrollSettings settings)
        {
            _distanceLimit = settings.FerryDistanceTiles * TileSize;
            _speed = settings.FerrySpeed;
            foreach (Point tile in settings.FerryPlatforms)
            {
                Vector2 position = new Vector2(tile.X * TileSize, tile.Y * TileSize);
                foreach (IBlock block in blocks)
                {
                    if (block.Type == BlockType.Platform && block.Position == position)
                    {
                        _platformStarts.TryAdd(block, position);
                        break;
                    }
                }
            }
        }

        public bool Update(MarioPlayer player, Rectangle previousBounds, bool wasGrounded, float elapsedSeconds)
        {
            if (_platformStarts.Count == 0 || _distanceLimit <= 0f || _speed <= 0f)
            {
                return false;
            }

            bool onBoard = IsOnBoard(player, previousBounds, wasGrounded);
            bool firstDeparture = false;
            if (_state == FerryState.Waiting)
            {
                if (!onBoard)
                {
                    return false;
                }
                _state = FerryState.Travelling;
                firstDeparture = !_hasDeparted;
                _hasDeparted = true;
            }

            if (_state == FerryState.Returning && onBoard)
            {
                _state = FerryState.Travelling;
            }

            if (_state == FerryState.Returning)
            {
                _distance = Math.Max(0f, _distance - ReturnSpeed * elapsedSeconds);
                if (_distance == 0f)
                {
                    _state = FerryState.Waiting;
                }
            }
            else if (_distance < _distanceLimit)
            {
                _distance = Math.Min(_distanceLimit, _distance + _speed * elapsedSeconds);
            }
            else if (!onBoard && wasGrounded && player.Velocity.Y >= 0f)
            {
                _state = FerryState.Returning;
            }

            foreach (KeyValuePair<IBlock, Vector2> platform in _platformStarts)
            {
                if (!platform.Key.IsDeleted)
                {
                    platform.Key.MoveTo(platform.Value + new Vector2(_distance, 0f));
                }
            }
            return firstDeparture;
        }

        private bool IsOnBoard(MarioPlayer player, Rectangle previousBounds, bool wasGrounded)
        {
            if (player.IsGravityReversed || player.Velocity.Y < 0f)
            {
                return false;
            }

            foreach (IBlock platform in _platformStarts.Keys)
            {
                Rectangle bounds = platform.PreviousBounds;
                if (platform.IsDeleted || player.Bounds.Right <= bounds.Left || player.Bounds.Left >= bounds.Right)
                {
                    continue;
                }
                bool standing = wasGrounded && Math.Abs(previousBounds.Bottom - bounds.Top) <= 2;
                bool landing = previousBounds.Bottom <= bounds.Top && player.Bounds.Bottom >= bounds.Top;
                if (standing || landing)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
