using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal class Koopa : Enemy
    {
        public const int KoopaWidth = 48;
        public const int KoopaHeight = 72;
        private const float WalkSpeed = 45f;
        private const float GridSize = 48f;
        private const float GazeRange = 3f * GridSize;
        private const float GazeVerticalRange = GridSize / 2f;
        private readonly Func<Vector2, KoopaShell> _createShell;
        private readonly bool _canFallOffLedges;
        private readonly bool _canBeScared;
        private bool _hasFled;

        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _koopaAnimations;
        private const float RemoveOffsetY = 100000f;

        // "Shy Koopa": Mario merely looking in this Koopa's direction scares it
        // out of its walker form. These are refreshed by LevelEnemyManager.
        public Vector2? ListenerPosition { get; set; }
        public FacingDirection? ListenerFacingDirection { get; set; }

        public override int Width
        {
            get
            {
                return KoopaWidth;
            }
        }

        public override int Height
        {
            get
            {
                return KoopaHeight;
            }
        }

        public override bool CanChangeDirectionOnEnemyCollision
        {
            get { return true; }
        }

        protected override bool TurnsAtLedges
        {
            get
            {
                return !_canFallOffLedges;
            }
        }

        public override Rectangle CollisionBounds
        {
            get
            {
                return new Rectangle(
                    (int)Position.X + 6,
                    (int)Position.Y + KoopaHeight / 2,
                    KoopaWidth - 12,
                    KoopaHeight / 2);
            }
        }

        public Koopa(
            ISprite sprite,
            Vector2 position,
            Func<Vector2, KoopaShell> createShell,
            bool canFallOffLedges = true,
            bool canBeScared = true)
            : base(sprite, position)
        {
            _koopaAnimations = KoopaSpriteFactory.CreateKoopaAnimations();
            Velocity.X = -WalkSpeed;
            _createShell = createShell;
            _canFallOffLedges = canFallOffLedges;
            _canBeScared = canBeScared;

            UpdateMovementAnimation(new GameTime(), _koopaAnimations);
        }

        public override void Update(GameTime gameTime)
        {
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = System.Math.Min(elapsedSeconds, 1f / 30f);

            if (!IsDead)
            {
                if (_canBeScared && !_hasFled && IsMarioFacingThisKoopa())
                {
                    FleeAsMovingShell();
                    UpdateMovementAnimation(gameTime, _koopaAnimations);
                    return;
                }

                if (!TryWalk(elapsedSeconds))
                {
                    Velocity.X = -Velocity.X;
                }
            }

            UpdateMovementAnimation(gameTime, _koopaAnimations);
        }

        private bool IsMarioFacingThisKoopa()
        {
            if (!ListenerPosition.HasValue || !ListenerFacingDirection.HasValue)
            {
                return false;
            }

            float deltaX = Bounds.Center.X - ListenerPosition.Value.X;
            float deltaY = Bounds.Center.Y - ListenerPosition.Value.Y;
            if (Math.Abs(deltaY) > GazeVerticalRange || Math.Abs(deltaX) > GazeRange)
            {
                return false;
            }

            if (deltaX == 0f)
            {
                return true;
            }

            bool koopaIsRightOfMario = deltaX > 0f;
            return koopaIsRightOfMario
                ? ListenerFacingDirection.Value == FacingDirection.Right
                : ListenerFacingDirection.Value == FacingDirection.Left;
        }

        private void FleeAsMovingShell()
        {
            // Move away from Mario so the surprise shell instantly slides across the level.
            float direction = -1f;
            if (ListenerPosition.HasValue && ListenerPosition.Value.X < Position.X)
            {
                direction = 1f;
            }

            KoopaShell shell = Stomp();
            if (shell == null)
            {
                return;
            }

            _hasFled = true;
            shell.Kick(direction);
            QueueProjectile(shell);
        }

        // when Mario stomps on Koopa, Koopa becomes KoopaShell
        public KoopaShell Stomp()
        {
            if (IsDead)
            {
                return null;
            }

            Kill();

            float shellX = Position.X + (Width - KoopaShell.ShellWidth) / 2f;
            float shellY = Position.Y + Height - KoopaShell.ShellHeight;

            Position = new Vector2(Position.X, RemoveOffsetY);

            return _createShell(new Vector2(shellX, shellY));
        }
    }
}
