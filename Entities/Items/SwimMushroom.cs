using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal sealed class SwimMushroom : Mushroom
    {
        protected override Color TintColor => new Color(130, 200, 255);

        public SwimMushroom(Vector2 position, ISprite sprite)
            : base(position, sprite)
        {
        }
    }
}
