using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Player;

namespace TeamUno.Mario.World
{
    internal sealed class LevelFinishSequence
    {
        private const float FlagpoleRunDelaySeconds = 0.6f;
        private const float LevelFinishDelaySeconds = 4.5f;
        private const float SlideSpeed = 180f;
        private const float WalkSpeed = 180f;
        private const float WalkStartOffset = 34f;
        private const float MaximumWalkFallSpeed = 900f;
        private Phase _phase;
        private float _waitRemaining;
        private float _flagpoleBottomPositionY;

        private enum Phase
        {
            FlagSlide,
            WaitBeforeWalk,
            WalkToCastle,
            WaitForFinish
        }

        public void BeginFlagSlide(MarioPlayer player, Rectangle flagpoleBounds)
        {
            _phase = Phase.FlagSlide;
            _flagpoleBottomPositionY = flagpoleBounds.Bottom - player.Bounds.Height;
            player.RequestFlagpoleSlide(flagpoleBounds);
            player.ClearControls();
            Vector2 position = new Vector2(
                flagpoleBounds.Center.X - player.Bounds.Width / 2f, player.Position.Y);
            player.ApplyMotion(position, new Vector2(0f, SlideSpeed), isGrounded: false);
        }

        public void BeginAfterBoss()
        {
            _phase = Phase.WaitForFinish;
            _waitRemaining = LevelFinishDelaySeconds;
        }

        public bool Update(MarioPlayer player, Level level, GameTime gameTime, float elapsedSeconds)
        {
            level.UpdateFlagpoleFlags(gameTime);
            switch (_phase)
            {
                case Phase.FlagSlide:
                    UpdateSlide(player, elapsedSeconds);
                    break;
                case Phase.WaitBeforeWalk:
                    _waitRemaining -= elapsedSeconds;
                    if (_waitRemaining <= 0f)
                    {
                        Vector2 position = new Vector2(
                            player.Position.X + WalkStartOffset, player.Position.Y);
                        player.ApplyMotion(position, Vector2.Zero, isGrounded: false);
                        player.SetHorizontalVelocity(WalkSpeed);
                        _phase = Phase.WalkToCastle;
                    }
                    break;
                case Phase.WalkToCastle:
                    UpdateWalk(player, level, elapsedSeconds);
                    break;
                case Phase.WaitForFinish:
                    _waitRemaining -= elapsedSeconds;
                    return _waitRemaining <= 0f;
            }

            return false;
        }

        private void UpdateSlide(MarioPlayer player, float elapsedSeconds)
        {
            player.UpdatePosition(elapsedSeconds);
            if (player.Position.Y < _flagpoleBottomPositionY)
            {
                return;
            }

            Vector2 position = new Vector2(player.Position.X, _flagpoleBottomPositionY);
            player.ApplyMotion(position, Vector2.Zero, isGrounded: true);
            player.StopFlagpoleSlide();
            _phase = Phase.WaitBeforeWalk;
            _waitRemaining = FlagpoleRunDelaySeconds;
        }

        private void UpdateWalk(MarioPlayer player, Level level, float elapsedSeconds)
        {
            elapsedSeconds = Math.Max(0f, elapsedSeconds);
            Rectangle previousBounds = player.Bounds;
            player.SetHorizontalVelocity(WalkSpeed);
            if (!player.IsGrounded)
            {
                player.ApplyGravity(elapsedSeconds, MaximumWalkFallSpeed);
            }

            player.UpdatePosition(elapsedSeconds);
            if (level.ResolveLevelFinishWalk(player, previousBounds))
            {
                player.ApplyMotion(player.Position, Vector2.Zero, isGrounded: true);
                _phase = Phase.WaitForFinish;
                _waitRemaining = LevelFinishDelaySeconds;
            }
        }
    }
}
