using TeamUno.Mario.Entities.Items;

namespace TeamUno.Mario.Entities.Blocks
{
    internal sealed class BowlingRewardBlockType : BrickBlockType
    {
        public override BlockHitResult HitFromBelow(ItemType? contents, bool canBreak, bool isSmall)
        {
            if (!canBreak)
            {
                return base.HitFromBelow(contents, canBreak, isSmall);
            }

            return new BlockHitResult(null, "Audio/SoundEffects/brick", ItemType.Star, breakBlock: true);
        }
    }
}
