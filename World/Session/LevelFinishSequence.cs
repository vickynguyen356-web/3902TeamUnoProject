using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Player;

namespace TeamUno.Mario.World
{
    internal sealed class LevelFinishSequence
    {
        private const float FlagpoleRunDelaySeconds = 0.6f;
        private const float LevelFinishDelaySeconds = 4.5f;
        private Phase _phase;
        private float _waitRemaining;

        private enum Phase
        {
            FlagSlide,
            WaitBeforeWalk,
            WalkToCastle,
            WaitForFinish
        }

        public void BeginFlagSlide()
        {
            _phase = Phase.FlagSlide;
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
                    player.UpdatePosition(elapsedSeconds);
                    if (!player.IsSlidingOnFlagpole)
                    {
                        _phase = Phase.WaitBeforeWalk;
                        _waitRemaining = FlagpoleRunDelaySeconds;
                    }
                    break;
                case Phase.WaitBeforeWalk:
                    _waitRemaining -= elapsedSeconds;
                    if (_waitRemaining <= 0f)
                    {
                        player.BeginLevelFinishWalk();
                        _phase = Phase.WalkToCastle;
                    }
                    break;
                case Phase.WalkToCastle:
                    Rectangle previousBounds = player.Bounds;
                    player.UpdateLevelFinishWalk(elapsedSeconds);
                    if (level.ResolveLevelFinishWalk(player, previousBounds))
                    {
                        player.StopLevelFinishWalk(player.Position.X);
                        _phase = Phase.WaitForFinish;
                        _waitRemaining = LevelFinishDelaySeconds;
                    }
                    break;
                case Phase.WaitForFinish:
                    _waitRemaining -= elapsedSeconds;
                    return _waitRemaining <= 0f;
            }

            return false;
        }
    }
}
