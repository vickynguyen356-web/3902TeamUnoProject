using TeamUno.Mario.Audio;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Collision.Handlers
{
    /// <summary>IEnemy vs IProjectile. 
    /// CHECKLIST:
    /// info.Side is relative to the IEnemy. (ex: in MarioEnemyCollisionHandler,
    /// Side == Bottom means a stomp.
    /// Mark dead entities dead/expired at the top of Handle() because Level.Update()
    /// takes care of that (cleans it up). TryDetect() in CollisionSystem makes handlers fire for objects that touch so
    /// OverlapWidth and OverlapHeight can be 0.</summary>
    internal class EnemyProjectileCollisionHandler : ICollisionHandler<IEnemy, IProjectile>
    {
        private readonly GameProgress _progress;

        public EnemyProjectileCollisionHandler(GameProgress progress)
        {
            System.ArgumentNullException.ThrowIfNull(progress);
            _progress = progress;
        }

        public void Handle(IEnemy enemy, IProjectile projectile, CollisionInfo info)
        {
            if (enemy.IsDead || projectile.IsDead || enemy is FireBarSegment
                || enemy is BulletBill || enemy is BulletBillCannon)
            {
                return;
            }

            bool marioFireball = projectile.Type == ProjectileType.Fireball && !projectile.IsEnemyProjectile;
            bool movingShell = projectile is KoopaShell shell && shell.IsMoving && !shell.IsKnockOff;
            if (!marioFireball && !movingShell)
            {
                return;
            }

            if (enemy is Bowser bowser)
            {
                if (!marioFireball)
                {
                    return;
                }
                bowser.TakeFireballHit();
                if (bowser.IsDead)
                {
                    _progress.AddScore(5000);
                }
            }
            else
            {
                enemy.Kill();
                _progress.AddScore(100);
            }

            SoundPlayer.Play("Audio/SoundEffects/kickkill");
            if (marioFireball)
            {
                projectile.Kill();
            }
        }
    }
}
