using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Collision.Handlers
{
    internal static class MarioTraversalCollisionHandler
    {
        public static bool TryHandle(MarioPlayer player, IBlock block, CollisionInfo info)
        {
            if (block.Type == BlockType.Vine)
            {
                HandleVineCollision(player, block);
                return true;
            }

            if (block.Type == BlockType.Pipe)
            {
                return TryEnterPipe(player, block, info);
            }

            if (block.Type == BlockType.FlagPole)
            {
                RequestFlagpoleSlide(player, block.Bounds, info.Side);
                return true;
            }

            return false;
        }

        private static void HandleVineCollision(MarioPlayer player, IBlock vine)
        {
            player.TryClimbVine(vine.Bounds);
            vine.RequestVineTravel(player.Bounds, player.IsClimbingVine);
        }

        private static bool TryEnterPipe(MarioPlayer player, IBlock pipe, CollisionInfo info)
        {
            if (pipe.DestinationArea == null)
            {
                return false;
            }

            Rectangle playerBounds = player.Bounds;
            Rectangle pipeBounds = pipe.Bounds;
            bool enteringFromTop = pipe.EntryDirection == null
                || pipe.EntryDirection.Equals("DOWN", StringComparison.OrdinalIgnoreCase);
            bool crossedPipeTop = info.FirstPreviousBounds.Bottom <= pipeBounds.Top
                && playerBounds.Bottom >= pipeBounds.Top;
            bool canEnterFromTop = enteringFromTop
                && (player.IsPipeEntryRequested
                    || player.IsCrouching)
                && crossedPipeTop
                && playerBounds.Center.X >= pipeBounds.Left
                && playerBounds.Center.X <= pipeBounds.Right;
            bool movingTowardPipe = pipe.EntryDirection != null
                && ((pipe.EntryDirection.Equals("RIGHT", StringComparison.OrdinalIgnoreCase)
                        && info.Side == CollisionSide.Right
                        && (player.MovementInput > 0f || player.Velocity.X > 0f))
                    || (pipe.EntryDirection.Equals("LEFT", StringComparison.OrdinalIgnoreCase)
                        && info.Side == CollisionSide.Left
                        && (player.MovementInput < 0f || player.Velocity.X < 0f)));

            if (!canEnterFromTop && !movingTowardPipe)
            {
                return false;
            }

            pipe.RequestTravel();
            player.ClearPipeEntryRequest();
            return true;
        }

        private static void RequestFlagpoleSlide(
            MarioPlayer player,
            Rectangle flagpoleBounds,
            CollisionSide collisionSide)
        {
            bool hitSide = collisionSide == CollisionSide.Left || collisionSide == CollisionSide.Right;
            if (hitSide && player.Velocity.X != 0)
            {
                player.RequestFlagpoleSlide(flagpoleBounds);
            }
        }
    }
}
