using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities;

namespace TeamUno.Mario.World
{
    internal readonly struct LevelUpdateContext
    {
        public Rectangle PlayerBounds { get; }
        public FacingDirection PlayerFacing { get; }
        public float LevelElapsedSeconds { get; }

        public LevelUpdateContext(Rectangle playerBounds, FacingDirection playerFacing, float levelElapsedSeconds)
        {
            PlayerBounds = playerBounds;
            PlayerFacing = playerFacing;
            LevelElapsedSeconds = levelElapsedSeconds;
        }
    }
}
