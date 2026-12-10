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
            if (IsStompingShell(player, shellBounds, info))
            {
                if (!shell.IsBowlingShell)
                {
                    HandleShellStomp(player, shell);
                    BouncePlayer(player, shellBounds);
                }

                return;
            }

            if (HandleMovingShellCollision(player, shell))
            {
                return;
            }

            if (info.Side == CollisionSide.Left || info.Side == CollisionSide.Right)
            {
                shell.Kick(info.Side == CollisionSide.Right ? 1f : -1f);
                return;
            }

            shell.ResetIdleTImer();
        }

        private static bool IsStompingShell(MarioPlayer player, Rectangle shellBounds, CollisionInfo info)
        {
            bool crossedShell;
            if (player.IsGravityReversed)
            {
                crossedShell = info.Side == CollisionSide.Top
                    && info.FirstPreviousBounds.Top >= shellBounds.Bottom
                    && player.Bounds.Top <= shellBounds.Bottom;
            }
            else
            {
                crossedShell = info.Side == CollisionSide.Bottom
                    && info.FirstPreviousBounds.Bottom <= shellBounds.Top
                    && player.Bounds.Bottom >= shellBounds.Top;
            }

            return player.Velocity.Y * player.GravityDirection > 0f && crossedShell;
        }

        private static void HandleShellStomp(MarioPlayer player, KoopaShell shell)
        {
            if (!shell.IsMoving)
            {
                float kickDirection = player.Bounds.Center.X < shell.Bounds.Center.X ? 1f : -1f;
                SoundPlayer.Play("Audio/SoundEffects/kickkill");
                shell.Kick(kickDirection);
                return;
            }

            SoundPlayer.Play("Audio/SoundEffects/stompswim");
            shell.Stop();
        }

        private static bool HandleMovingShellCollision(MarioPlayer player, KoopaShell shell)
        {
            if (!shell.IsMoving)
            {
                return false;
            }

            if (shell.CanDamageMario)
            {
                player.TakeDamage();
            }

            return true;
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
