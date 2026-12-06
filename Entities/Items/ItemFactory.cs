using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal static class ItemFactory
    {
        private static Texture2D _itemTexture;
        private static Texture2D _goombaMushroomTexture;
        private static Texture2D _slowFireFlowerTexture;

        public static void Initialize(
            Texture2D itemTexture, Texture2D goombaMushroomTexture, Texture2D slowFireFlowerTexture)
        {
            ArgumentNullException.ThrowIfNull(itemTexture);
            ArgumentNullException.ThrowIfNull(goombaMushroomTexture);
            ArgumentNullException.ThrowIfNull(slowFireFlowerTexture);

            _itemTexture = itemTexture;
            _goombaMushroomTexture = goombaMushroomTexture;
            _slowFireFlowerTexture = slowFireFlowerTexture;
        }

        public static IItem Create(ItemType type, Vector2 position)
        {
            if (type == ItemType.GoombaMushroom)
            {
                return new GoombaMushroom(position, ItemSpriteFactory.Create(_goombaMushroomTexture));
            }

            if (type == ItemType.SlowFireFlower)
            {
                return new SlowFireFlower(position, ItemSpriteFactory.Create(_slowFireFlowerTexture));
            }

            // create requested item at the given position. each item gets a new sprite so its animation runs seperately
            ISprite sprite = ItemSpriteFactory.Create(_itemTexture);

            switch (type)
            {
                case ItemType.Mushroom:
                    return new Mushroom(position, sprite);
                case ItemType.FireFlowerMushroom:
                    return new FireFlowerMushroom(position, sprite);
                case ItemType.FireFlower:
                    return new FireFlower(position, sprite);
                case ItemType.FloatingCoin:
                    return new FloatingCoin(position, sprite);
                case ItemType.Star:
                    return new Star(position, sprite);
                case ItemType.OneUpMushroom:
                    return new OneUpMushroom(position, sprite);
                case ItemType.SwimMushroom:
                    return new SwimMushroom(position, sprite);
                case ItemType.DecoyCoin:
                    return new DecoyCoin(position, sprite);
                case ItemType.LifeLossMushroom:
                    return new LifeLossMushroom(position, sprite);
                case ItemType.BlockCoin:
                    return new BlockCoin(position, sprite);
                default:
                    // Reject any type that this factory does not support.
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
