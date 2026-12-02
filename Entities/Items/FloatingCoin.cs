using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal class FloatingCoin : Item
    {
        public FloatingCoin(Vector2 position, ISprite sprite)
            : base(position, sprite, ItemSpriteFactory.CreateFloatingCoinAnimation())
        {
        }
    }
}
