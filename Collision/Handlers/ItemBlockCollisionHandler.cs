using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Collision.Handlers
{
    internal class ItemBlockCollisionHandler : ICollisionHandler<IItem, IBlock>
    {
        public void Handle(IItem item, IBlock block, CollisionInfo info)
        {
            if (item.IsExpired || block.IsDeleted
                || item is not Item pickup || !pickup.CollidesWithBlocks)
            {
                return;
            }

            // items can move through these blocks
            if (block.Type == BlockType.Empty || block.Type == BlockType.Invisible
                || block.Type == BlockType.Vine
                || block.Type == BlockType.FlagPole)
            {
                return;
            }

            Rectangle itemBounds = item.Bounds;
            Rectangle blockBounds = block.Bounds;
            // another collision might have already moved the item away
            if (itemBounds.Right < blockBounds.Left || itemBounds.Left > blockBounds.Right
                || itemBounds.Bottom < blockBounds.Top || itemBounds.Top > blockBounds.Bottom)
            {
                return;
            }

            Vector2 position = item.Position;
            Vector2 velocity = item.CurrentVelocity;
            // A fast coin can reach the floor before its narrow hitbox registers a side hit
            CollisionSide side = info.Side;
            if (pickup.IsBeingThrown && pickup.PreviousBottom <= blockBounds.Top
                && itemBounds.Bottom >= blockBounds.Top && velocity.Y > 0f)
            {
                side = CollisionSide.Bottom;
            }

            switch (side)
            {
                case CollisionSide.Bottom:
                    if (velocity.Y < 0f || itemBounds.Right <= blockBounds.Left
                        || itemBounds.Left >= blockBounds.Right)
                    {
                        return;
                    }
                    position.Y = blockBounds.Top - itemBounds.Height;
                    pickup.Land(position);
                    return;
                case CollisionSide.Top:
                    if (velocity.Y >= 0f || block.Type == BlockType.Platform)
                    {
                        return;
                    }
                    position.Y = blockBounds.Bottom;
                    velocity.Y = 0f;
                    break;
                case CollisionSide.Right:
                    if (velocity.X <= 0f || block.Type == BlockType.Platform
                        || itemBounds.Bottom <= blockBounds.Top || itemBounds.Top >= blockBounds.Bottom)
                    {
                        return;
                    }
                    position.X = blockBounds.Left - itemBounds.Width;
                    velocity.X = -velocity.X;
                    break;
                case CollisionSide.Left:
                    if (velocity.X >= 0f || block.Type == BlockType.Platform
                        || itemBounds.Bottom <= blockBounds.Top || itemBounds.Top >= blockBounds.Bottom)
                    {
                        return;
                    }
                    position.X = blockBounds.Right;
                    velocity.X = -velocity.X;
                    break;
                default:
                    return;
            }

            item.ApplyMotion(position, velocity);
        }
    }
}
