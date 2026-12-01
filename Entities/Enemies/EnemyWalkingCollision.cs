using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal static class EnemyWalkingCollision
    {
        private const int GroundProbeDepth = 4;

        public static bool CanWalkTo(
            IReadOnlyList<IBlock> blocks,
            Rectangle currentBounds,
            Rectangle nextBounds,
            float horizontalVelocity,
            bool turnsAtLedges)
        {
            int aheadX = nextBounds.Right;
            if (horizontalVelocity < 0f)
            {
                aheadX = nextBounds.Left - 1;
            }

            // check for ground under the enemy and just ahead of its feet
            Rectangle groundAhead = new Rectangle(aheadX, currentBounds.Bottom, 1, GroundProbeDepth);
            Rectangle groundBelow = new Rectangle(
                currentBounds.Left, currentBounds.Bottom, currentBounds.Width, GroundProbeDepth);
            bool hasGroundBelow = false;
            bool hasGroundAhead = false;

            foreach (IBlock block in blocks)
            {
                if (!block.SupportsEnemies)
                {
                    continue;
                }

                Rectangle blockBounds = block.Bounds;
                if (block.BlocksEnemyMovement && nextBounds.Intersects(blockBounds))
                {
                    return false;
                }

                if (blockBounds.Top >= currentBounds.Bottom)
                {
                    hasGroundBelow = hasGroundBelow || groundBelow.Intersects(blockBounds);
                    hasGroundAhead = hasGroundAhead || groundAhead.Intersects(blockBounds);
                }
            }

            return !turnsAtLedges || !hasGroundBelow || hasGroundAhead;
        }
    }
}
