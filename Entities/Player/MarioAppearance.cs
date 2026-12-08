using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Player
{
    internal class MarioAppearance
    {
        private const float StarColorDuration = 0.12f;
        private const float DamageFlashDurationSeconds = 0.1f;
        private const float DamageFlashOpacity = 0.3f;

        private static readonly Color SlowdownTint = new Color(140, 175, 215);

        private static readonly Color[] StarColors =
        {
            Color.White, Color.Red, Color.Green, Color.Blue
        };

        private readonly ISprite _sprite;
        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _superAnimations;
        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _smallAnimations;
        private readonly IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> _fireAnimations;
        private readonly IReadOnlyDictionary<PlayerForm, SpriteAnimation> _sprintRunAnimations;
        private SpriteAnimation _formTransitionAnimation;
        private float _starColorTime;
        private float _damageFlashTime;
        private bool _isDamageFlashDim;

        public bool IsDamageFlashDim
        {
            get
            {
                return _isDamageFlashDim;
            }
        }

        public MarioAppearance(ISprite sprite)
        {
            ArgumentNullException.ThrowIfNull(sprite);

            _sprite = sprite;
            _superAnimations = MarioSpriteFactory.CreateSuperAnimations();
            _smallAnimations = MarioSpriteFactory.CreateSmallAnimations();
            _fireAnimations = MarioSpriteFactory.CreateFireAnimations();
            _sprintRunAnimations = new Dictionary<PlayerForm, SpriteAnimation>
            {
                { PlayerForm.Small, MarioSpriteFactory.CreateSprintRunAnimation(PlayerForm.Small) },
                { PlayerForm.Super, MarioSpriteFactory.CreateSprintRunAnimation(PlayerForm.Super) },
                { PlayerForm.Fire, MarioSpriteFactory.CreateSprintRunAnimation(PlayerForm.Fire) }
            };
        }

        public void ResetStarColors()
        {
            _starColorTime = 0f;
        }

        public void UpdateStarColors(float elapsedSeconds, bool isStarActive, bool isDead)
        {
            if (isStarActive && !isDead)
            {
                _starColorTime = _starColorTime + elapsedSeconds;
            }
            else
            {
                _starColorTime = 0f;
            }
        }

        public void UpdateDamageFlash(float elapsedSeconds, bool isDead, bool isInvulnerable)
        {
            if (isDead || !isInvulnerable)
            {
                _damageFlashTime = 0f;
                _isDamageFlashDim = false;
                return;
            }

            _damageFlashTime = _damageFlashTime + elapsedSeconds;
            while (_damageFlashTime >= DamageFlashDurationSeconds)
            {
                _damageFlashTime = _damageFlashTime - DamageFlashDurationSeconds;
                _isDamageFlashDim = !_isDamageFlashDim;
            }
        }

        public void StartDamageFlash()
        {
            _damageFlashTime = 0f;
            _isDamageFlashDim = false;
        }

        public void StartFormTransition(PlayerForm sourceForm, PlayerForm targetForm)
        {
            _formTransitionAnimation = MarioSpriteFactory.CreateFormTransitionAnimation(sourceForm, targetForm);
            _sprite.Update(new GameTime(), _formTransitionAnimation);
        }

        public void EndFormTransition()
        {
            _formTransitionAnimation = null;
        }

        public void Update(GameTime gameTime, MarioPlayer player, bool isSprinting)
        {
            GameTime animationTime = gameTime;
            bool holdingStillOnVine = player.IsClimbingVine && Math.Abs(player.Velocity.Y) < 0.01f;
            if (holdingStillOnVine)
            {
                animationTime = new GameTime();   // zero elapsed time, so the frame doesn't advance
            }

            _sprite.Update(animationTime, GetAnimation(player, isSprinting));
        }

        private SpriteAnimation GetAnimation(MarioPlayer player, bool isSprinting)
        {
            if (player.IsChangingForm)
            {
                return _formTransitionAnimation;
            }

            if (isSprinting && player.AnimationState == EntityAnimationState.Run)
            {
                return _sprintRunAnimations[player.Form];
            }

            IReadOnlyDictionary<EntityAnimationState, SpriteAnimation> formAnimations;
            switch (player.Form)
            {
                case PlayerForm.Small:
                    formAnimations = _smallAnimations;
                    break;
                case PlayerForm.Fire:
                    formAnimations = _fireAnimations;
                    break;
                default:
                    formAnimations = _superAnimations;
                    break;
            }

            SpriteAnimation animation;
            if (formAnimations.TryGetValue(player.AnimationState, out animation))
            {
                return animation;
            }

            return formAnimations[EntityAnimationState.Idle];
        }

        public void Draw(SpriteBatch spriteBatch, MarioPlayer player)
        {
            Color tint = Color.White;
            if (player.IsStarActive && !player.IsDead)
            {
                // change colors while the star timer is running
                int colorIndex = (int)(_starColorTime / StarColorDuration) % StarColors.Length;
                tint = StarColors[colorIndex];
            }
            else if (player.IsSlowedByItem && !player.IsDead)
            {
                tint = SlowdownTint;
            }

            if (player.IsDamageFlashDim)
            {
                tint = tint * DamageFlashOpacity;
            }

            FacingDirection facingDirection = player.FacingDirection;
            float rotation = 0f;
            if (player.IsGravityReversed)
            {
                rotation = MathHelper.Pi;
                if (facingDirection == FacingDirection.Left)
                {
                    facingDirection = FacingDirection.Right;
                }
                else
                {
                    facingDirection = FacingDirection.Left;
                }
            }

            _sprite.Draw(spriteBatch, player.Bounds, facingDirection, tint,
                rotation, rotateAroundCenter: player.IsGravityReversed);
        }

        public void Reset()
        {
            _starColorTime = 0f;
            _damageFlashTime = 0f;
            _isDamageFlashDim = false;
            _formTransitionAnimation = null;
            _sprite.Reset();
        }
    }
}
