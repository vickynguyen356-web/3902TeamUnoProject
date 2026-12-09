using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Collision.Handlers
{
    /// <summary>MarioPlayer vs Block
    /// CHECKLIST:
    /// info.Side is relative to the player. (ex: in MarioEnemyCollisionHandler,
    /// Side == Bottom means a stomp.
    /// Mark dead entities dead/expired at the top of Handle() because Level.Update()
    /// takes care of that (cleans it up). TryDetect() in CollisionSystem makes handlers fire for objects that touch so
    /// OverlapWidth and OverlapHeight can be 0.</summary>
    internal class MarioBlockCollisionHandler : ICollisionHandler<MarioPlayer, IBlock>
    {
        public void Handle(MarioPlayer player, IBlock block, CollisionInfo info)
        {
            if (ShouldIgnoreCollision(player, block))
            {
                return;
            }

            if (MarioTraversalCollisionHandler.TryHandle(player, block, info))
            {
                return;
            }

            if (block.Type == BlockType.Axe)
            {
                return;
            }

            if (block.Type == BlockType.Empty)
            {
                return;
            }

            Rectangle blockBounds = block.Bounds;
            if (info.IsSwept)
            {
                ResolveSweptCollision(player, block, blockBounds, info.Side);
                return;
            }

            if (block.Type == BlockType.Invisible)
            {
                ResolveHeadHit(player, block, blockBounds, info.FirstPreviousBounds);
                return;
            }

            if (ResolveLanding(player, blockBounds, info.FirstPreviousBounds))
            {
                block.ActivateMovingPlatform();
                if (block.Type == BlockType.Spring)
                {
                    player.BounceFromSpring();
                }

                return;
            }

            if (block.Type == BlockType.Platform)
            {
                return;
            }

            if (ResolveHeadHit(player, block, blockBounds, info.FirstPreviousBounds))
            {
                return;
            }

            ResolveHorizontalCollision(player, blockBounds, info.FirstPreviousBounds);
        }

        private static bool ShouldIgnoreCollision(MarioPlayer player, IBlock block)
        {
            return player.IsDead
                || block.IsDeleted
                || player.IsChangingForm
                || (player.IsSlidingOnFlagpole && block.Type != BlockType.Ground);
        }

        private static bool ResolveLanding(
            MarioPlayer player,
            Rectangle blockBounds,
            Rectangle previousPlayerBounds)
        {
            Rectangle playerBounds = player.Bounds;
            Vector2 velocity = player.Velocity;
            bool crossedSurface = previousPlayerBounds.Bottom <= blockBounds.Top
                && playerBounds.Bottom >= blockBounds.Top;
            if (player.IsGravityReversed)
            {
                crossedSurface = previousPlayerBounds.Top >= blockBounds.Bottom
                    && playerBounds.Top <= blockBounds.Bottom;
            }

            bool horizontalSupport = playerBounds.Right > blockBounds.Left
                && playerBounds.Left < blockBounds.Right;
            if (velocity.Y * player.GravityDirection < 0f || !crossedSurface || !horizontalSupport)
            {
                return false;
            }

            Vector2 position = player.Position;
            position.Y = blockBounds.Top - playerBounds.Height;
            if (player.IsGravityReversed)
            {
                position.Y = blockBounds.Bottom;
            }

            velocity.Y = 0;
            player.ApplyMotion(position, velocity, isGrounded: true);
            player.StopFlagpoleSlide();
            return true;
        }

        private static bool ResolveHeadHit(
            MarioPlayer player,
            IBlock block,
            Rectangle blockBounds,
            Rectangle previousPlayerBounds)
        {
            Rectangle playerBounds = player.Bounds;
            Vector2 velocity = player.Velocity;
            bool crossedSurface = previousPlayerBounds.Top >= blockBounds.Bottom
                && playerBounds.Top <= blockBounds.Bottom;
            if (player.IsGravityReversed)
            {
                crossedSurface = previousPlayerBounds.Bottom <= blockBounds.Top
                    && playerBounds.Bottom >= blockBounds.Top;
            }

            int horizontalOverlap = Math.Min(playerBounds.Right, blockBounds.Right)
                - Math.Max(playerBounds.Left, blockBounds.Left);
            bool blockIsUnderMajority = horizontalOverlap * 2 > playerBounds.Width;
            bool blockIsUnderCenterOnTie = horizontalOverlap * 2 == playerBounds.Width
                && playerBounds.Center.X >= blockBounds.Left
                && playerBounds.Center.X < blockBounds.Right;
            if (velocity.Y * player.GravityDirection >= 0f || !crossedSurface
                || (!blockIsUnderMajority && !blockIsUnderCenterOnTie))
            {
                return false;
            }

            Vector2 position = player.Position;
            position.Y = blockBounds.Bottom;
            if (player.IsGravityReversed)
            {
                position.Y = blockBounds.Top - playerBounds.Height;
            }

            velocity.Y = 0;
            player.ApplyMotion(position, velocity, isGrounded: false);
            block.HitFromBelow(!player.IsSmall, player.IsSmall);
            return true;
        }

        private static void ResolveHorizontalCollision(
            MarioPlayer player,
            Rectangle blockBounds,
            Rectangle previousPlayerBounds)
        {
            Rectangle playerBounds = player.Bounds;
            if (playerBounds.Bottom <= blockBounds.Top || playerBounds.Top >= blockBounds.Bottom)
            {
                return;
            }

            Vector2 position = player.Position;
            Vector2 velocity = player.Velocity;

            if (velocity.X > 0
                && previousPlayerBounds.Right <= blockBounds.Left
                && playerBounds.Right >= blockBounds.Left)
            {
                position.X = blockBounds.Left - playerBounds.Width;
                velocity.X = 0;
            }
            else if (velocity.X < 0
                && previousPlayerBounds.Left >= blockBounds.Right
                && playerBounds.Left <= blockBounds.Right)
            {
                position.X = blockBounds.Right;
                velocity.X = 0;
            }
            else
            {
                return;
            }

            player.ApplyMotion(position, velocity, player.IsGrounded);
        }

        private static void ResolveSweptCollision(
            MarioPlayer player,
            IBlock block,
            Rectangle blockBounds,
            CollisionSide side)
        {
            bool isLanding = player.IsGravityReversed
                ? side == CollisionSide.Top
                : side == CollisionSide.Bottom;
            bool isHeadHit = player.IsGravityReversed
                ? side == CollisionSide.Bottom
                : side == CollisionSide.Top;

            if (block.Type == BlockType.Platform && !isLanding)
            {
                return;
            }

            if (block.Type == BlockType.Invisible && !isHeadHit)
            {
                return;
            }

            Vector2 position = player.Position;
            Vector2 velocity = player.Velocity;
            if (isLanding)
            {
                position.Y = player.IsGravityReversed
                    ? blockBounds.Bottom
                    : blockBounds.Top - player.Bounds.Height;
                velocity.Y = 0f;
                player.ApplyMotion(position, velocity, isGrounded: true);
                player.StopFlagpoleSlide();
                block.ActivateMovingPlatform();
                if (block.Type == BlockType.Spring)
                {
                    player.BounceFromSpring();
                }

                return;
            }

            if (isHeadHit)
            {
                position.Y = player.IsGravityReversed
                    ? blockBounds.Top - player.Bounds.Height
                    : blockBounds.Bottom;
                velocity.Y = 0f;
                player.ApplyMotion(position, velocity, isGrounded: false);
                block.HitFromBelow(!player.IsSmall, player.IsSmall);
                return;
            }

            if (side == CollisionSide.Right)
            {
                position.X = blockBounds.Left - player.Bounds.Width;
                velocity.X = 0f;
            }
            else if (side == CollisionSide.Left)
            {
                position.X = blockBounds.Right;
                velocity.X = 0f;
            }
            else
            {
                return;
            }

            player.ApplyMotion(position, velocity, player.IsGrounded);
        }
    }
}
