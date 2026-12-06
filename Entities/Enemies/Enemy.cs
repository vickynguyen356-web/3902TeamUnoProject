using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal abstract class Enemy : IEnemy, IProjectileEmitter, ICollidable
    {
        private const float MaximumElapsedSeconds = 1f / 30f;

        protected readonly EnemyStateMachine StateMachine;
        protected readonly ISprite Sprite;
        protected Vector2 Velocity;
        private IReadOnlyList<IBlock> _worldBlocks;
        private const float Gravity = 1500f;
        private const float MaximumFallSpeed = 700f;
        private const float DeathFallSpeed = -250f;

        private Vector2 _position;
        private readonly List<IProjectile> _projectiles;
        private readonly IReadOnlyList<IProjectile> _readOnlyProjectiles;
        private readonly List<IEnemy> _enemySpawns;
        private readonly IReadOnlyList<IEnemy> _readOnlyEnemySpawns;

        public Vector2 Position
        {
            get
            {
                return _position;
            }
            set
            {
                _position = value;
            }
        }

        public abstract int Width
        {
            get;
        }

        public abstract int Height
        {
            get;
        }

        protected Enemy(ISprite sprite, Vector2 position)
        {
            ArgumentNullException.ThrowIfNull(sprite);

            Sprite = sprite;
            Position = position;
            _projectiles = new List<IProjectile>();
            _readOnlyProjectiles = _projectiles.AsReadOnly();
            _enemySpawns = new List<IEnemy>();
            _readOnlyEnemySpawns = _enemySpawns.AsReadOnly();

            StateMachine = new EnemyStateMachine();
        }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)Position.X,
                    (int)Position.Y,
                    Width,
                    Height);
            }
        }

        public virtual Rectangle CollisionBounds
        {
            get
            {
                return Bounds;
            }
        }

        public bool IsDead
        {
            get
            {
                return StateMachine.IsDead;
            }
        }

        public virtual bool CollidesWithBlocks
        {
            get { return true; }
        }

        public virtual bool CanChangeDirectionOnEnemyCollision
        {
            get { return false; }
        }

        Vector2 IEnemy.Velocity
        {
            get
            {
                return Velocity;
            }
            set
            {
                Velocity = value;
            }
        }

        protected virtual Color TintColor
        {
            get
            {
                return Color.White;
            }
        }
        public abstract void Update(GameTime gameTime);

        public IReadOnlyList<IProjectile> Projectiles
        {
            get
            {
                return _readOnlyProjectiles;
            }
        }

        internal IReadOnlyList<IEnemy> EnemySpawns
        {
            get
            {
                return _readOnlyEnemySpawns;
            }
        }

        public void UpdateDeathFall(GameTime gameTime)
        {
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = Math.Min(elapsedSeconds, MaximumElapsedSeconds);

            Velocity.X = 0f;
            Velocity.Y = Math.Min(Velocity.Y + Gravity * elapsedSeconds, MaximumFallSpeed);
            Position = new Vector2(Position.X, Position.Y + Velocity.Y * elapsedSeconds);
        }

        public virtual void UpdateGravity(GameTime gameTime)
        {
            if (IsDead || this is PiranhaPlant)
            {
                return;
            }

            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = Math.Min(elapsedSeconds, MaximumElapsedSeconds);
            Velocity.Y = Math.Min(Velocity.Y + Gravity * elapsedSeconds, MaximumFallSpeed);
            Position = new Vector2(Position.X, Position.Y + Velocity.Y * elapsedSeconds);
        }

        protected virtual bool TurnsAtLedges
        {
            get
            {
                return true;
            }
        }

        public void SetWorldBlocks(IReadOnlyList<IBlock> blocks)
        {
            _worldBlocks = blocks;
        }

        protected bool TryWalk(float elapsedSeconds)
        {
            float nextX = Position.X + Velocity.X * elapsedSeconds;
            Rectangle nextBounds = new Rectangle((int)nextX, (int)Position.Y, Width, Height);
            if (_worldBlocks != null && Velocity.X != 0f
                && !EnemyWalkingCollision.CanWalkTo(_worldBlocks, Bounds, nextBounds, Velocity.X, TurnsAtLedges))
            {
                return false;
            }

            Position = new Vector2(nextX, Position.Y);
            return true;
        }

        protected void QueueProjectile(ProjectileType type, Vector2 position, Vector2 velocity)
        {
            IProjectile projectile = ProjectileFactory.Create(type, position, velocity, true);
            _projectiles.Add(projectile);
        }

        protected void QueueProjectile(IProjectile projectile)
        {
            ArgumentNullException.ThrowIfNull(projectile);
            _projectiles.Add(projectile);
        }

        public void ClearProjectiles()
        {
            _projectiles.Clear();
        }

        protected void QueueEnemySpawn(IEnemy enemy)
        {
            ArgumentNullException.ThrowIfNull(enemy);
            _enemySpawns.Add(enemy);
        }

        internal void ClearEnemySpawns()
        {
            _enemySpawns.Clear();
        }

        protected void UpdateMovementAnimation(
            GameTime gameTime,
            IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> animations)
        {
            StateMachine.Update(Velocity);

            SpriteAnimation animation;
            if (!animations.TryGetValue(StateMachine.AnimationState, out animation))
            {
                animation = animations[EntityAnimationState.Idle];
            }

            Sprite.Update(gameTime, animation);
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            Sprite.Draw(
                spriteBatch,
                Bounds,
                StateMachine.FacingDirection,
                TintColor);
        }

        public virtual void TakeDamage()
        {
            StateMachine.TakeDamage();
        }

        public virtual void Kill()
        {
            if (!IsDead)
            {
                // small hop before falling
                Velocity = new Vector2(0f, DeathFallSpeed);
            }

            StateMachine.Kill();
        }
    }
}
