using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Collision.Handlers
{
    internal class EnemyBlockCollisionHandler : ICollisionHandler<IEnemy, IBlock>
    {
        public void Handle(IEnemy enemy, IBlock block, CollisionInfo info)
        {
            if (enemy.IsDead || !enemy.CollidesWithBlocks || !block.SupportsEnemies)
            {
                return;
            }

            // platforms only support enemies landing from above
            if (info.Side != CollisionSide.Bottom && !block.BlocksEnemyMovement)
            {
                return;
            }

            Rectangle blockBounds = block.Bounds;
            Rectangle enemyBounds = enemy.CollisionBounds;
            Rectangle visualBounds = enemy.Bounds;
            Vector2 position = enemy.Position;
            Vector2 velocity = enemy.Velocity;

            // the collision side is relative to the enemy
            switch (info.Side)
            {
                case CollisionSide.Right:
                    if (velocity.X <= 0f || !HasVerticalOverlap(enemyBounds, blockBounds))
                    {
                        return;
                    }
                    position.X = blockBounds.Left - (enemyBounds.Right - visualBounds.Left);
                    velocity.X = -velocity.X;
                    break;
                case CollisionSide.Left:
                    if (velocity.X >= 0f || !HasVerticalOverlap(enemyBounds, blockBounds))
                    {
                        return;
                    }
                    position.X = blockBounds.Right - (enemyBounds.Left - visualBounds.Left);
                    velocity.X = -velocity.X;
                    break;
                case CollisionSide.Bottom:
                    if (velocity.Y < 0f || !HasHorizontalOverlap(enemyBounds, blockBounds))
                    {
                        return;
                    }
                    position.Y = blockBounds.Top - (enemyBounds.Bottom - visualBounds.Top);
                    velocity.Y = 0f;
                    break;
                case CollisionSide.Top:
                    if (velocity.Y >= 0f || !HasHorizontalOverlap(enemyBounds, blockBounds))
                    {
                        return;
                    }
                    position.Y = blockBounds.Bottom - (enemyBounds.Top - visualBounds.Top);
                    velocity.Y = 0f;
                    break;
                default:
                    return;
            }

            enemy.Position = position;
            enemy.Velocity = velocity;

            if (info.Side == CollisionSide.Top)
            {
                block.HitFromBelow(canBreak: false);
            }
        }

        private static bool HasVerticalOverlap(Rectangle enemyBounds, Rectangle blockBounds)
        {
            return enemyBounds.Bottom > blockBounds.Top && enemyBounds.Top < blockBounds.Bottom;
        }

        private static bool HasHorizontalOverlap(Rectangle enemyBounds, Rectangle blockBounds)
        {
            return enemyBounds.Right > blockBounds.Left && enemyBounds.Left < blockBounds.Right;
        }
    }
}
