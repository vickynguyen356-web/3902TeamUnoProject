using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.Audio;

namespace TeamUno.Mario.Collision.Handlers
{
    /// <summary>Marioplayer vs IProjectile. 
    /// CHECKLIST:
    /// info.Side is relative to Mario. (ex: in MarioEnemyCollisionHandler,
    /// Side == Bottom means a stomp.
    /// Mark dead entities dead/expired at the top of Handle() because Level.Update()
    /// takes care of that (cleans it up). TryDetect() in CollisionSystem makes handlers fire for objects that touch so
    /// OverlapWidth and OverlapHeight can be 0.</summary>
    internal class MarioProjectileCollisionHandler : ICollisionHandler<MarioPlayer, IProjectile>
    {
        public void Handle(MarioPlayer first, IProjectile second, CollisionInfo info)
        {
            if (second.IsDead || first.IsDead || first.IsChangingForm || first.IsSlidingOnFlagpole)
            {
                return;
            }

            // mario is in star mode, everything gets removed
            if (first.IsStarActive)
            {
                second.Kill();
                return;
            }

            KoopaShell shell = second as KoopaShell;
            if (shell != null)
            {
                if (shell.IsKnockOff)
                {
                    return;
                }

                if (first.IsStarActive)
                {
                    second.Kill();
                    return;
                }

                HandleShellCollision(first, shell, info);
                return;
            }

            if (!second.IsEnemyProjectile || first.IsStarActive)
            {
                return;
            }

            first.TakeDamage();
            second.Kill();
        }

        private static void HandleShellCollision(MarioPlayer player, KoopaShell shell, CollisionInfo info)
        {
            Rectangle shellBounds = shell.Bounds;
            bool crossedShell = info.Side == CollisionSide.Bottom
                && info.FirstPreviousBounds.Bottom <= shellBounds.Top
                && player.Bounds.Bottom >= shellBounds.Top;
            if (player.IsGravityReversed)
            {
                crossedShell = info.Side == CollisionSide.Top
                    && info.FirstPreviousBounds.Top >= shellBounds.Bottom
                    && player.Bounds.Top <= shellBounds.Bottom;
            }

            bool isStomping = player.Velocity.Y * player.GravityDirection > 0f && crossedShell;

            if (isStomping)
            {
                if (shell.IsMoving)
                {
                    SoundPlayer.Play("Audio/SoundEffects/stompswim");
                    shell.Stop();
                }
                else
                {
                    float kickDirection;
                    if (player.Bounds.Center.X < shellBounds.Center.X)
                    {
                        kickDirection = 1f;
                    }
                    else
                    {
                        kickDirection = -1f;
                    }
                    SoundPlayer.Play("Audio/SoundEffects/kickkill");
                    shell.Kick(kickDirection);
                }

                BouncePlayer(player, shellBounds);
                return;
            }

            if (shell.IsMoving)
            {
                if (shell.CanDamageMario)
                {
                    player.TakeDamage();
                }

                return;
            }

            if (info.Side != CollisionSide.Left && info.Side != CollisionSide.Right)
            {
                shell.ResetIdleTImer();
                return;
            }

            float direction;
            if (info.Side == CollisionSide.Right)
            {
                direction = 1f;
            }
            else
            {
                direction = -1f;
            }

            shell.Kick(direction);
        }

        private static void BouncePlayer(MarioPlayer player, Rectangle shellBounds)
        {
            Vector2 position = player.Position;
            position.Y = shellBounds.Top - player.Bounds.Height;
            if (player.IsGravityReversed)
            {
                position.Y = shellBounds.Bottom;
            }

            Vector2 velocity = player.Velocity;
            velocity.Y = -350f * player.GravityDirection;
            player.ApplyMotion(position, velocity, isGrounded: false);
        }
    }
}
