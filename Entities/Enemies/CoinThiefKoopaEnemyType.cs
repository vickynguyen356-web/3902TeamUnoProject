using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Enemies
{
    internal sealed class CoinThiefKoopaEnemyType : IEnemyType
    {
        public IEnemy Create(Vector2 position, int sourceSpriteTileId)
        {
            return new CoinThiefKoopa(position);
        }
    }
}
