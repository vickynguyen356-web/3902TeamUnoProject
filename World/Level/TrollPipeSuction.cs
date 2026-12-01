using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class TrollPipeSuction
    {
        private const int TileSize = 48;
        private const float PipePullDistance = 144f;
        private const float PipePullSpeed = 210f;
        private const float FlagSuctionStartDistance = TileSize * 3f;
        private const float FlagSuctionRange = TileSize * 32f;
        private const float FlagMinimumPullSpeed = 15f;
        private const float FlagMaximumPullSpeed = 1100f;
        private const float FlagPullAcceleration = 160f;

        private readonly IReadOnlyList<IBlock> _pipes;
        private readonly IBlock _flagpole;
        private readonly bool _flagSuction;
        private float _strongestFlagApproach;
        private float _flagSuctionSpeed;

        public TrollPipeSuction(IReadOnlyList<IBlock> pipes, IBlock flagpole, bool flagSuction)
        {
            _pipes = pipes;
            _flagpole = flagpole;
            _flagSuction = flagSuction;
        }

        public void Update(MarioPlayer player, float elapsedSeconds)
        {
            if (player.IsGravityReversed)
            {
                return;
            }

            foreach (IBlock pipe in _pipes)
            {
                if (pipe.IsDeleted || pipe.DestinationArea == null)
                {
                    continue;
                }

                if (string.Equals(pipe.EntryDirection, "UP", StringComparison.OrdinalIgnoreCase))
                {
                    if (PullTowardCeilingPipe(player, pipe, elapsedSeconds))
                    {
                        return;
                    }
                    continue;
                }

                bool entersLeft = string.Equals(pipe.EntryDirection, "LEFT", StringComparison.OrdinalIgnoreCase);
                bool entersRight = string.Equals(pipe.EntryDirection, "RIGHT", StringComparison.OrdinalIgnoreCase);
                if (entersLeft || entersRight)
                {
                    if (PullTowardSidePipe(player, pipe, entersLeft, elapsedSeconds))
                    {
                        return;
                    }
                    continue;
                }

                if (PullTowardFloorPipe(player, pipe, elapsedSeconds))
                {
                    return;
                }
            }
        }

        private static bool PullTowardFloorPipe(MarioPlayer player, IBlock pipe, float elapsedSeconds)
        {
            if (player.Velocity.Y < 0f
                || (pipe.EntryDirection != null
                    && !pipe.EntryDirection.Equals("DOWN", StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            float horizontalDistance = pipe.Bounds.Center.X - player.Bounds.Center.X;
            float heightAbovePipe = pipe.Bounds.Top - player.Bounds.Bottom;
            if (Math.Abs(horizontalDistance) > PipePullDistance
                || heightAbovePipe < -4f || heightAbovePipe > PipePullDistance)
            {
                return false;
            }

            Vector2 position = player.Position;
            float movement = Math.Min(Math.Abs(horizontalDistance), PipePullSpeed * elapsedSeconds);
            position.X += Math.Sign(horizontalDistance) * movement;
            Vector2 velocity = player.Velocity;
            velocity.X = 0f;
            player.ApplyMotion(position, velocity, player.IsGrounded);

            if (Math.Abs(pipe.Bounds.Center.X - player.Bounds.Center.X) <= 2f
                && Math.Abs(heightAbovePipe) <= 4f)
            {
                pipe.RequestTravel();
            }
            return true;
        }

        private static bool PullTowardCeilingPipe(MarioPlayer player, IBlock pipe, float elapsedSeconds)
        {
            const float LiftRange = 432f;
            const float LiftSpeed = 300f;
            float horizontalDistance = pipe.Bounds.Center.X - player.Bounds.Center.X;
            float heightBelowPipe = player.Position.Y - pipe.Bounds.Bottom;
            if (Math.Abs(horizontalDistance) > PipePullDistance
                || heightBelowPipe < -2f || heightBelowPipe > LiftRange)
            {
                return false;
            }

            Vector2 position = player.Position;
            float horizontalStep = Math.Min(Math.Abs(horizontalDistance), PipePullSpeed * elapsedSeconds);
            position.X += Math.Sign(horizontalDistance) * horizontalStep;
            bool fitsWidth = position.X >= pipe.Bounds.Left
                && position.X + player.Bounds.Width <= pipe.Bounds.Right;
            if (fitsWidth)
            {
                position.Y = Math.Max(pipe.Bounds.Bottom, position.Y - LiftSpeed * elapsedSeconds);
            }
            player.ApplyMotion(position, Vector2.Zero, isGrounded: false);

            if (Math.Abs(pipe.Bounds.Center.X - player.Bounds.Center.X) <= 2f
                && player.Position.Y <= pipe.Bounds.Bottom + 2f)
            {
                pipe.RequestTravel();
            }
            return true;
        }

        private bool PullTowardSidePipe(MarioPlayer player, IBlock pipe, bool entersLeft, float elapsedSeconds)
        {
            float mouthPosition = pipe.Bounds.Left - player.Bounds.Width;
            if (entersLeft)
            {
                mouthPosition = pipe.Bounds.Right;
            }

            float horizontalDistance = mouthPosition - player.Position.X;
            bool onEntrySide = horizontalDistance >= 0f;
            if (entersLeft)
            {
                onEntrySide = horizontalDistance <= 0f;
            }
            if (!onEntrySide || player.Bounds.Top > pipe.Bounds.Bottom)
            {
                return false;
            }

            float pullSpeed = PipePullSpeed;
            float pullRange = PipePullDistance;
            if (_flagSuction && _flagpole != null)
            {
                float distanceToFlag = Math.Max(0f, _flagpole.Bounds.Left - player.Bounds.Right);
                if (distanceToFlag > FlagSuctionStartDistance && _flagSuctionSpeed == 0f)
                {
                    return false;
                }

                float approach = Math.Clamp(1f - distanceToFlag / FlagSuctionStartDistance, 0f, 1f);
                _strongestFlagApproach = Math.Max(_strongestFlagApproach, approach);
                float approachSpeed = FlagMinimumPullSpeed
                    + _strongestFlagApproach * _strongestFlagApproach * _strongestFlagApproach
                        * (FlagMaximumPullSpeed - FlagMinimumPullSpeed);
                _flagSuctionSpeed = Math.Max(_flagSuctionSpeed, approachSpeed);
                if (_strongestFlagApproach >= 1f / 3f)
                {
                    _flagSuctionSpeed = Math.Min(FlagMaximumPullSpeed,
                        _flagSuctionSpeed + FlagPullAcceleration * elapsedSeconds);
                }
                pullSpeed = _flagSuctionSpeed;
                pullRange = FlagSuctionRange;
            }

            if (Math.Abs(horizontalDistance) > pullRange)
            {
                return false;
            }

            Vector2 position = player.Position;
            float movement = Math.Min(Math.Abs(horizontalDistance), pullSpeed * elapsedSeconds);
            position.X += Math.Sign(horizontalDistance) * movement;
            player.ApplyMotion(position, player.Velocity, player.IsGrounded);

            bool fitsOpening = player.Bounds.Top >= pipe.Bounds.Top - 2
                && player.Bounds.Bottom <= pipe.Bounds.Bottom + 4;
            if (Math.Abs(player.Position.X - mouthPosition) <= 2f && fitsOpening)
            {
                pipe.RequestTravel();
            }
            return true;
        }

    }
}
