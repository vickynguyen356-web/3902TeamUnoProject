using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Collision.Handlers;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.Collision;

namespace TeamUno.Mario.World
{
    /// <summary>
    /// Handles collision detection and resolution for the game world.
    /// </summary>
    internal class CollisionSystem
    {
        private readonly ICollisionHandler<MarioPlayer, IBlock> _marioBlockHandler;
        private readonly ICollisionHandler<MarioPlayer, IEnemy> _marioEnemyHandler;
        private readonly ICollisionHandler<MarioPlayer, IItem> _marioItemHandler;
        private readonly ICollisionHandler<MarioPlayer, IProjectile> _marioProjectileHandler;
        private readonly ICollisionHandler<IEnemy, IBlock> _enemyBlockHandler;
        private readonly ICollisionHandler<IItem, IBlock> _itemBlockHandler;
        private readonly ICollisionHandler<IEnemy, IProjectile> _enemyProjectileHandler;
        private readonly ICollisionHandler<IProjectile, IBlock> _projectileBlockHandler;
        private readonly ICollisionHandler<IEnemy, IEnemy> _enemyEnemyHandler;
        private readonly ICollisionHandler<IProjectile, IProjectile> _projectileProjectileHandler;

        public CollisionSystem(
            ICollisionHandler<MarioPlayer, IBlock> marioBlockHandler,
            ICollisionHandler<MarioPlayer, IEnemy> marioEnemyHandler,
            ICollisionHandler<MarioPlayer, IItem> marioItemHandler,
            ICollisionHandler<MarioPlayer, IProjectile> marioProjectileHandler,
            ICollisionHandler<IEnemy, IBlock> enemyBlockHandler,
            ICollisionHandler<IItem, IBlock> itemBlockHandler,
            ICollisionHandler<IEnemy, IProjectile> enemyProjectileHandler,
            ICollisionHandler<IProjectile, IBlock> projectileBlockHandler,
            ICollisionHandler<IEnemy, IEnemy> enemyEnemyHandler,
            ICollisionHandler<IProjectile, IProjectile> projectileProjectileHandler)
        {
            ArgumentNullException.ThrowIfNull(marioBlockHandler);
            ArgumentNullException.ThrowIfNull(marioEnemyHandler);
            ArgumentNullException.ThrowIfNull(marioItemHandler);
            ArgumentNullException.ThrowIfNull(marioProjectileHandler);
            ArgumentNullException.ThrowIfNull(enemyBlockHandler);
            ArgumentNullException.ThrowIfNull(itemBlockHandler);
            ArgumentNullException.ThrowIfNull(enemyProjectileHandler);
            ArgumentNullException.ThrowIfNull(projectileBlockHandler);
            ArgumentNullException.ThrowIfNull(enemyEnemyHandler);
            ArgumentNullException.ThrowIfNull(projectileProjectileHandler);

            _marioBlockHandler = marioBlockHandler;
            _marioEnemyHandler = marioEnemyHandler;
            _marioItemHandler = marioItemHandler;
            _marioProjectileHandler = marioProjectileHandler;
            _enemyBlockHandler = enemyBlockHandler;
            _itemBlockHandler = itemBlockHandler;
            _enemyProjectileHandler = enemyProjectileHandler;
            _projectileBlockHandler = projectileBlockHandler;
            _enemyEnemyHandler = enemyEnemyHandler;
            _projectileProjectileHandler = projectileProjectileHandler;
        }

        // Default, add or swap handlers here.
        public static CollisionSystem CreateDefault(GameProgress progress)
        {
            return new CollisionSystem(
                new MarioBlockCollisionHandler(),
                new MarioEnemyCollisionHandler(progress),
                new MarioItemCollisionHandler(progress),
                new MarioProjectileCollisionHandler(),
                new EnemyBlockCollisionHandler(),
                new ItemBlockCollisionHandler(),
                new EnemyProjectileCollisionHandler(progress),
                new ProjectileBlockCollisionHandler(),
                new EnemyEnemyCollisionHandler(),
                new ProjectileProjectileCollisionHandler());
        }

        /* Lists which entity types can collide. Each pairing calls Process to resolve the collision. 
         Only the player needs to know where it was last frame, thus the other collision pairings have Rectangle.Empty passed.*/

        /// <summary>
        /// Runs every collision check for this frame.
        /// previousPlayerBounds must get received before player moves this frame.
        /// isJumpHeld isn't used yet (TODO: jump/bounce handling).
        /// </summary>
        public void Update(GameSession session, Rectangle previousPlayerBounds, bool isJumpHeld = false)
        {
            ArgumentNullException.ThrowIfNull(session);

            Level level = session.Level;
            MarioPlayer[] players = new MarioPlayer[] { session.Player };
            IEnumerable<IBlock> visibleBlocks = level.Blocks
                .Where(block => block.Type != BlockType.Invisible);

            ProcessDistinctPairs(level.Enemies, _enemyEnemyHandler);
            Process(level.Enemies, visibleBlocks, Rectangle.Empty, _enemyBlockHandler);
            Process(level.Items, visibleBlocks, Rectangle.Empty, _itemBlockHandler);
            Process(level.Projectiles, visibleBlocks, Rectangle.Empty, _projectileBlockHandler);
            ProcessDistinctPairs(level.Projectiles, _projectileProjectileHandler);

            Process(
                players,
                level.Blocks,
                previousPlayerBounds,
                _marioBlockHandler,
                detectSweptCollision: true);
            Process(level.Enemies, level.Projectiles, Rectangle.Empty, _enemyProjectileHandler);
            Process(players, level.Enemies, previousPlayerBounds, _marioEnemyHandler);
            Process(players, level.Items, previousPlayerBounds, _marioItemHandler);
            Process(players, level.Projectiles, previousPlayerBounds, _marioProjectileHandler);
        }

        /// <summary>
        /// Detects overlapping pair, then calls handler for each detection.
        /// Pairs are collected first, then handlers can add projectiles to level without
        /// breaking loops.
        /// </summary>
        /// <typeparam name="TFirst"></typeparam>
        /// <typeparam name="TSecond"></typeparam>
        /// <param name="firsts"></param>
        /// <param name="seconds"></param>
        /// <param name="firstPreviousBounds"></param>
        /// <param name="handler"></param>
        private static void Process<TFirst, TSecond>(
            IEnumerable<TFirst> firsts,
            IEnumerable<TSecond> seconds,
            Rectangle firstPreviousBounds,
            ICollisionHandler<TFirst, TSecond> handler,
            bool detectSweptCollision = false)
            where TFirst : ICollidable
            where TSecond : ICollidable
        {
            List<(TFirst First, TSecond Second)> pairs =
                new List<(TFirst, TSecond)>();
            List<TSecond> secondItems = new List<TSecond>(seconds);

            foreach (TFirst first in firsts)
            {
                if (!HasCollisionBounds(first))
                {
                    continue;
                }

                foreach (TSecond second in secondItems)
                {
                    if (!HasCollisionBounds(second))
                    {
                        continue;
                    }

                    CollisionInfo info;
                    if (TryDetect(
                        GetCollisionBounds(first),
                        GetCollisionBounds(second),
                        firstPreviousBounds,
                        out info,
                        detectSweptCollision))
                    {
                        pairs.Add((first, second));
                    }
                }
            }

            foreach ((TFirst First, TSecond Second) pair in pairs)
            {
                CollisionInfo currentInfo;
                if (TryDetect(
                    GetCollisionBounds(pair.First),
                    GetCollisionBounds(pair.Second),
                    firstPreviousBounds,
                    out currentInfo,
                    detectSweptCollision))
                {
                    handler.Handle(pair.First, pair.Second, currentInfo);
                }
            }
        }

        private static void ProcessDistinctPairs<T>(
            IReadOnlyList<T> objects, ICollisionHandler<T, T> handler)
            where T : ICollidable
        {
            for (int firstIndex = 0; firstIndex < objects.Count; firstIndex = firstIndex + 1)
            {
                for (int secondIndex = firstIndex + 1; secondIndex < objects.Count; secondIndex = secondIndex + 1)
                {
                    T first = objects[firstIndex];
                    T second = objects[secondIndex];
                    if (!HasCollisionBounds(first) || !HasCollisionBounds(second))
                    {
                        continue;
                    }

                    CollisionInfo info;
                    if (TryDetect(
                        GetCollisionBounds(first),
                        GetCollisionBounds(second),
                        Rectangle.Empty,
                        out info))
                    {
                        handler.Handle(first, second, info);
                    }
                }
            }
        }

        private static Rectangle GetCollisionBounds(ICollidable entity)
        {
            IBlock block = entity as IBlock;
            if (block != null && block.Type == BlockType.Flag)
            {
                return Rectangle.Empty;
            }

            IEnemy enemy = entity as IEnemy;
            return enemy == null ? entity.Bounds : enemy.CollisionBounds;
        }

        private static bool HasCollisionBounds(ICollidable entity)
        {
            IBlock block = entity as IBlock;
            if (block != null && block.Type == BlockType.Flag)
            {
                return false;
            }

            IItem item = entity as IItem;
            return item == null || !item.IsEmergingFromBlock;
        }

        /// <summary>
        /// Axis-aligned rectangle overlap testing. If the rectangles overlap, 
        /// which side of the 'first' object was touched is also taken into account.
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="firstPreviousBounds"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        private static bool TryDetect(
            Rectangle first,
            Rectangle second,
            Rectangle firstPreviousBounds,
            out CollisionInfo info,
            bool detectSweptCollision = false)
        {
            int left = Math.Max(first.Left, second.Left);
            int right = Math.Min(first.Right, second.Right);
            int top = Math.Max(first.Top, second.Top);
            int bottom = Math.Min(first.Bottom, second.Bottom);

            int overlapWidth = right - left;
            int overlapHeight = bottom - top;

            // Edge contact counts when there is overlap on the other axis; corner-only contact does not.
            bool overlaps = overlapWidth >= 0
                && overlapHeight >= 0
                && (overlapWidth != 0 || overlapHeight != 0);
            CollisionSide side;
            bool hasPreviousBounds = firstPreviousBounds.Width > 0
                && firstPreviousBounds.Height > 0;
            if (detectSweptCollision
                && hasPreviousBounds
                && TryGetSweptCollisionSide(firstPreviousBounds, first, second, out side))
            {
                info = new CollisionInfo(
                    side,
                    Math.Max(0, overlapWidth),
                    Math.Max(0, overlapHeight),
                    firstPreviousBounds,
                    isSwept: true);
                return true;
            }

            if (!overlaps)
            {
                info = default(CollisionInfo);
                return false;
            }

            if (overlapWidth < overlapHeight)
            {
                // Shallower overlap is the axis object came in on: left/right contact.
                side = first.Center.X < second.Center.X ? CollisionSide.Right : CollisionSide.Left;
            }
            else
            {
                // Screen Y grows downward, so smaller Y means 'first' is above 'second'.
                side = first.Center.Y < second.Center.Y ? CollisionSide.Bottom : CollisionSide.Top;
            }

            info = new CollisionInfo(side, overlapWidth, overlapHeight, firstPreviousBounds);
            return true;
        }

        private static bool TryGetSweptCollisionSide(
            Rectangle previous,
            Rectangle current,
            Rectangle target,
            out CollisionSide side)
        {
            float deltaX = current.X - previous.X;
            float deltaY = current.Y - previous.Y;
            float xEntry;
            float xExit;
            float yEntry;
            float yExit;
            CollisionSide xSide;
            CollisionSide ySide;

            if (!GetAxisTimes(
                previous.Left,
                previous.Right,
                target.Left,
                target.Right,
                deltaX,
                CollisionSide.Right,
                CollisionSide.Left,
                out xEntry,
                out xExit,
                out xSide)
                || !GetAxisTimes(
                    previous.Top,
                    previous.Bottom,
                    target.Top,
                    target.Bottom,
                    deltaY,
                    CollisionSide.Bottom,
                    CollisionSide.Top,
                    out yEntry,
                    out yExit,
                    out ySide))
            {
                side = CollisionSide.None;
                return false;
            }

            float entryTime = Math.Max(xEntry, yEntry);
            float exitTime = Math.Min(xExit, yExit);
            if (entryTime < 0f || entryTime > 1f || entryTime >= exitTime || exitTime < 0f)
            {
                side = CollisionSide.None;
                return false;
            }

            side = xEntry > yEntry ? xSide : ySide;
            float leftAtImpact = previous.Left + deltaX * entryTime;
            float rightAtImpact = previous.Right + deltaX * entryTime;
            float topAtImpact = previous.Top + deltaY * entryTime;
            float bottomAtImpact = previous.Bottom + deltaY * entryTime;
            float overlapX = Math.Min(rightAtImpact, target.Right)
                - Math.Max(leftAtImpact, target.Left);
            float overlapY = Math.Min(bottomAtImpact, target.Bottom)
                - Math.Max(topAtImpact, target.Top);
            if (side == CollisionSide.Right || side == CollisionSide.Left)
            {
                return overlapY > 0f;
            }

            if (side == CollisionSide.Top || side == CollisionSide.Bottom)
            {
                return overlapX > 0f;
            }

            return false;
        }

        private static bool GetAxisTimes(
            float firstMinimum,
            float firstMaximum,
            float secondMinimum,
            float secondMaximum,
            float delta,
            CollisionSide positiveSide,
            CollisionSide negativeSide,
            out float entryTime,
            out float exitTime,
            out CollisionSide side)
        {
            if (delta > 0f)
            {
                entryTime = (secondMinimum - firstMaximum) / delta;
                exitTime = (secondMaximum - firstMinimum) / delta;
                side = positiveSide;
                return true;
            }

            if (delta < 0f)
            {
                entryTime = (secondMaximum - firstMinimum) / delta;
                exitTime = (secondMinimum - firstMaximum) / delta;
                side = negativeSide;
                return true;
            }

            if (firstMaximum < secondMinimum || firstMinimum > secondMaximum)
            {
                entryTime = 0f;
                exitTime = 0f;
                side = CollisionSide.None;
                return false;
            }

            entryTime = float.NegativeInfinity;
            exitTime = float.PositiveInfinity;
            side = CollisionSide.None;
            return true;
        }
    }
}
