using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal sealed class SlowFireFlower : Item
    {
        public SlowFireFlower(Vector2 position, ISprite sprite)
            : base(position, sprite, ItemSpriteFactory.CreateSlowFireFlowerAnimation())
        {
        }
    }
}
