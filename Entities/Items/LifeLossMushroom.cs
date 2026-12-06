using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal sealed class LifeLossMushroom : Item
    {
        protected override Color TintColor => new Color(195, 115, 215);

        public LifeLossMushroom(Vector2 position, ISprite sprite)
            : base(position, sprite, ItemSpriteFactory.CreateMushroomAnimation())
        {
        }
    }
}
