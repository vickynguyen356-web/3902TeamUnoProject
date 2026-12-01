using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Audio;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Player
{
    internal sealed class MarioFireballs
    {
        private const float FireballCooldownSeconds = 0.3f;
        private const int MaximumActiveFireballs = 2;
        private readonly List<IProjectile> _activeFireballs = new List<IProjectile>();
        private float _cooldownTimeRemaining;

        public void Update(float elapsedSeconds)
        {
            _cooldownTimeRemaining = Math.Max(0f, _cooldownTimeRemaining - elapsedSeconds);
            for (int index = _activeFireballs.Count - 1; index >= 0; index = index - 1)
            {
                if (_activeFireballs[index].IsDead)
                {
                    _activeFireballs.RemoveAt(index);
                }
            }
        }

        public IProjectile TryThrow(
            PlayerStateMachine stateMachine, Rectangle marioBounds, FacingDirection facingDirection)
        {
            if (_cooldownTimeRemaining > 0f
                || _activeFireballs.Count >= MaximumActiveFireballs
                || !stateMachine.TryThrowFireball())
            {
                return null;
            }

            float direction = -1f; // left
            if (facingDirection == FacingDirection.Right)
            {
                direction = 1f; // right
            }

            Vector2 position = new Vector2(
                marioBounds.Right,
                marioBounds.Center.Y - Fireball.FireballHeight / 2f);
            if (direction < 0)
            {
                position.X = marioBounds.Left - Fireball.FireballWidth;
            }

            Vector2 velocity = new Vector2(direction * Fireball.HorizontalSpeed, -Fireball.BlockBounceSpeed);
            IProjectile fireball = ProjectileFactory.Create(
                ProjectileType.Fireball, position, velocity, isEnemyProjectile: false);
            // keep references after the level collects the newly fired projectiles
            _activeFireballs.Add(fireball);
            SoundPlayer.Play("Audio/SoundEffects/fireball");
            _cooldownTimeRemaining = FireballCooldownSeconds;
            return fireball;
        }

        public void Reset()
        {
            _cooldownTimeRemaining = 0f;
            _activeFireballs.Clear();
        }
    }
}
