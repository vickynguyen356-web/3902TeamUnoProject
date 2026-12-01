using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class ShellGate
    {
        private const int TileSize = 48;
        private const int ApproachDistanceTiles = 5;
        private const int ShellSpawnRowOffset = 3;
        private readonly Level _level;
        private readonly Point _gateTile;
        private bool _hasFinishedSpawning;
        private bool _canSpawnOnApproach = true;

        public ShellGate(Level level)
        {
            _level = level;
            _gateTile = level.Definition.Trolls.ShellGate;
        }

        public void Update(MarioPlayer player)
        {
            if (_hasFinishedSpawning || _gateTile == Point.Zero || player.IsDead || player.IsChangingForm)
            {
                return;
            }

            float gateLeft = _gateTile.X * TileSize;
            if (player.Bounds.Right < gateLeft - TileSize * ApproachDistanceTiles)
            {
                _canSpawnOnApproach = true;
                return;
            }
            if (!_canSpawnOnApproach || player.Bounds.Left >= gateLeft)
            {
                return;
            }
            _canSpawnOnApproach = false;
            if (HasUsableShellOrKoopa())
            {
                return;
            }

            _hasFinishedSpawning = _level.Definition.Vines.Count == 0;
            Vector2 position = new Vector2(gateLeft - KoopaShell.ShellWidth - TileSize,
                (_gateTile.Y + ShellSpawnRowOffset) * TileSize - KoopaShell.ShellHeight);
            KoopaShell shell = EnemyFactory.CreateKoopaShell(position);
            shell.Kick(-1f);
            _level.AddProjectile(shell);
        }

        private bool HasUsableShellOrKoopa()
        {
            foreach (IProjectile projectile in _level.Projectiles)
            {
                if (projectile is KoopaShell shell && !shell.IsDead && !shell.IsKnockOff)
                {
                    return true;
                }
            }
            foreach (IEnemy enemy in _level.Enemies)
            {
                if (enemy is Koopa && !enemy.IsDead)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
