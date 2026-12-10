using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal sealed class CoinThiefKoopa : Koopa
    {
        private const float WalkSpeed = 60f;
        private const float PatrolDistance = 288f;
        private readonly float _patrolStart;
        private FloatingCoin _coin;

        public event Action<IItem> CoinDropped;

        public CoinThiefKoopa(Vector2 position)
            : base(EnemyFactory.CreateEnemySprite(), position, CreateBowlingShell,
                canFallOffLedges: false, canBeScared: false)
        {
            _patrolStart = position.X;
            Velocity = new Vector2(WalkSpeed, 0f);
        }

        private static KoopaShell CreateBowlingShell(Vector2 position)
        {
            KoopaShell shell = EnemyFactory.CreateKoopaShell(position);
            shell.IsBowlingShell = true;
            return shell;
        }

        public void TryStealCoin(List<IItem> items)
        {
            if (IsDead || _coin != null)
            {
                return;
            }

            for (int index = 0; index < items.Count; index++)
            {
                if (items[index] is FloatingCoin coin && coin is not DecoyCoin
                    && !coin.IsExpired && !coin.IsBeingThrown && CollisionBounds.Intersects(coin.Bounds))
                {
                    _coin = coin;
                    items.RemoveAt(index);
                    return;
                }
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (!IsDead)
            {
                if (Position.X <= _patrolStart)
                {
                    Velocity = new Vector2(WalkSpeed, Velocity.Y);
                }
                else if (Position.X >= _patrolStart + PatrolDistance)
                {
                    Velocity = new Vector2(-WalkSpeed, Velocity.Y);
                }
            }

            base.Update(gameTime);
            if (_coin != null)
            {
                _coin.ApplyMotion(new Vector2(Bounds.Center.X - _coin.Width / 2f,
                    Bounds.Top - _coin.Height), Vector2.Zero);
                _coin.Update(gameTime);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
            _coin?.Draw(spriteBatch);
        }

        public override void Kill()
        {
            base.Kill();
            if (_coin != null)
            {
                _coin.ApplyMotion(new Vector2(Bounds.Center.X - _coin.Width / 2f,
                    Bounds.Bottom - _coin.Height), Vector2.Zero);
                CoinDropped?.Invoke(_coin);
                _coin = null;
            }
        }
    }
}
