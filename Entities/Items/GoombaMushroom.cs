using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal sealed class GoombaMushroom : Mushroom
    {
        public GoombaMushroom(Vector2 position, ISprite sprite)
            : base(position, sprite, ItemSpriteFactory.CreateGoombaMushroomAnimation())
        {
        }
    }
}
