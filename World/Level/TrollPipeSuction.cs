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
        private const float PipePullDistance = TileSize * 3f;
        private const float PipePullSpeed = 210f;
        private const float FlagTriggerDistance = TileSize * 3f;
        private const float FlagPullRange = TileSize * 32f;
        private const float MinimumFlagPullSpeed = 15f;
        private const float MaximumFlagPullSpeed = 1100f;
        private const float FlagPullAcceleration = 160f;

        private readonly IReadOnlyList<IBlock> _pipes;
        private readonly IBlock _flagpole;
        private readonly IBlock _flagPipe;
        private float _closestFlagApproach;
        private float _flagPullSpeed;

        public TrollPipeSuction(IReadOnlyList<IBlock> pipes, IBlock flagpole, bool flagSuction)
        {
            _pipes = pipes;
            _flagpole = flagpole;
            if (flagSuction && flagpole != null)
            {
                // The last automatic pipe before the flag pulls Mario back
                foreach (IBlock pipe in pipes)
                {
                    if (pipe.Bounds.Right <= flagpole.Bounds.Left
                        && (_flagPipe == null || pipe.Bounds.Right > _flagPipe.Bounds.Right))
                    {
                        _flagPipe = pipe;
                    }
                }
            }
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

                float distance = pipe.Bounds.Center.X - player.Bounds.Center.X;
                float height = pipe.Bounds.Top - player.Bounds.Bottom;
                float speed = PipePullSpeed;
                Vector2 velocity = player.Velocity;
                if (pipe == _flagPipe)
                {
                    speed = GetFlagPullSpeed(player, elapsedSeconds);
                    if (speed == 0f || Math.Abs(distance) > FlagPullRange)
                    {
                        continue;
                    }
                }
                else
                {
                    if (velocity.Y < 0f || Math.Abs(distance) > PipePullDistance
                        || height < -4f || height > PipePullDistance)
                    {
                        continue;
                    }
                    velocity.X = 0f;
                }

                Vector2 position = player.Position;
                position.X += Math.Sign(distance) * Math.Min(Math.Abs(distance), speed * elapsedSeconds);
                player.ApplyMotion(position, velocity, player.IsGrounded);
                if (Math.Abs(pipe.Bounds.Center.X - player.Bounds.Center.X) <= 2
                    && Math.Abs(height) <= 4 && velocity.Y >= 0f)
                {
                    pipe.RequestTravel();
                }
                return;
            }
        }

        private float GetFlagPullSpeed(MarioPlayer player, float elapsedSeconds)
        {
            float distance = _flagpole.Bounds.Left - player.Bounds.Right;
            if (distance > FlagTriggerDistance && _flagPullSpeed == 0f)
            {
                return 0f;
            }

            float approach = Math.Clamp(1f - distance / FlagTriggerDistance, 0f, 1f);
            _closestFlagApproach = Math.Max(_closestFlagApproach, approach);
            float strength = _closestFlagApproach * _closestFlagApproach * _closestFlagApproach;
            float speed = MinimumFlagPullSpeed + strength * (MaximumFlagPullSpeed - MinimumFlagPullSpeed);
            _flagPullSpeed = Math.Max(_flagPullSpeed, speed);
            if (_closestFlagApproach >= 1f / 3f)
            {
                _flagPullSpeed = Math.Min(MaximumFlagPullSpeed, _flagPullSpeed + FlagPullAcceleration * elapsedSeconds);
            }
            return _flagPullSpeed;
        }
    }
}
