using TeamUno.Mario.Entities.Sprites;

namespace TeamUno.Mario.Entities.Enemies
{
    internal static class PiranhaSpriteFactory
    {
        internal static SpriteAnimation CreatePiranhaAnimation(int sourceTileId)
        {
            const float FrameDurationSeconds = 4f / 60f;
            return new SpriteAnimation(
                FrameDurationSeconds,
                EnemySpriteSheet.CreateEnemyIdFrame(sourceTileId, 16, 32),
                EnemySpriteSheet.CreateEnemyIdFrame(sourceTileId + 1, 16, 32));
        }
    }
}
