// this file selects the art for each item
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal static class ItemSpriteFactory
    {
        // Level tiles use 48 world units for a 16-pixel source tile.
        public const float SpriteScale = 3f;
        // each animation frame lasts 0.15 seconds
        private const float FrameDuration = 0.15f;
        private const int AnimationFrameCount = 4;
        private const int FireFlowerFrameWidth = 16;
        private const int FireFlowerFrameSpacing = 18;
        private static readonly Rectangle MushroomSource = new Rectangle(0, 8, 16, 16);
        private static readonly Rectangle FireFlowerSource = new Rectangle(
            32, 8,
            FireFlowerFrameSpacing * (AnimationFrameCount - 1) + FireFlowerFrameWidth,
            FireFlowerFrameWidth);

        public static ISprite Create(Texture2D itemSheet)
        {
            // create a sprite using item sheet
            return new SpriteSheetSprite(itemSheet, SpriteScale);
        }

        internal static Texture2D CreateGoombaMushroomTexture(Texture2D itemSheet)
        {
            return CreateRecoloredTexture(itemSheet, MushroomSource, GetGoombaMushroomColor);
        }

        internal static Texture2D CreateSlowFireFlowerTexture(Texture2D itemSheet)
        {
            return CreateRecoloredTexture(itemSheet, FireFlowerSource, GetGrayscaleColor);
        }

        internal static SpriteAnimation CreateMushroomAnimation()
        {
            return new SpriteAnimation(FrameDuration, new SpriteFrame(MushroomSource, MushroomSource));
        }

        internal static SpriteAnimation CreateGoombaMushroomAnimation()
        {
            return new SpriteAnimation(FrameDuration, CreateFrame(0, 0, MushroomSource.Width));
        }

        internal static SpriteAnimation CreateOneUpMushroomAnimation()
        {
            return new SpriteAnimation(FrameDuration, CreateFrame(0, 26, 16));
        }

        internal static SpriteAnimation CreateFireFlowerAnimation()
        {
            return CreateAnimation(
                FireFlowerSource.X, FireFlowerSource.Y, FireFlowerFrameWidth, FireFlowerFrameSpacing);
        }

        internal static SpriteAnimation CreateSlowFireFlowerAnimation()
        {
            return CreateAnimation(0, 0, FireFlowerFrameWidth, FireFlowerFrameSpacing);
        }

        internal static SpriteAnimation CreateStarAnimation()
        {
            // use the four star pictures
            return CreateAnimation(106, 8, 16, 18);
        }

        internal static SpriteAnimation CreateFloatingCoinAnimation()
        {
            // coin pictures are 8 pixels wide with starts 10 pixels apart
            return CreateAnimation(180, 36, 8, 10);
        }

        internal static SpriteAnimation CreateBlockCoinAnimation()
        {
            // both coin types use same pictures but their item classes have different movement
            return CreateFloatingCoinAnimation();
        }

        private static Texture2D CreateRecoloredTexture(
            Texture2D itemSheet, Rectangle source, Func<Color, Color> recolor)
        {
            Color[] pixels = new Color[source.Width * source.Height];
            itemSheet.GetData(0, source, pixels, 0, pixels.Length);
            for (int index = 0; index < pixels.Length; index++)
            {
                pixels[index] = recolor(pixels[index]);
            }

            Texture2D texture = new Texture2D(itemSheet.GraphicsDevice, source.Width, source.Height);
            texture.SetData(pixels);
            return texture;
        }

        private static Color GetGoombaMushroomColor(Color color)
        {
            if (color == new Color(230, 156, 33))
            {
                return new Color(156, 74, 0);
            }

            if (color == new Color(181, 49, 32))
            {
                return Color.Black;
            }

            if (color == new Color(255, 254, 255))
            {
                return new Color(255, 206, 197);
            }

            return color;
        }

        private static Color GetGrayscaleColor(Color color)
        {
            int gray = (color.R + color.G + color.B) / 3;
            return new Color(gray, gray, gray, (int)color.A);
        }

        private static SpriteAnimation CreateAnimation(int x, int y, int width, int spacing)
        {
            SpriteFrame[] frames = new SpriteFrame[AnimationFrameCount];
            // move across sheet to select 4 animation frames
            for (int index = 0; index < frames.Length; index = index + 1)
            {
                frames[index] = CreateFrame(x + index * spacing, y, width);
            }

            // combine pictures with time each picture stays visible.
            return new SpriteAnimation(FrameDuration, frames);
        }

        private static SpriteFrame CreateFrame(int x, int y, int width)
        {
            Rectangle sourceRectangle = new Rectangle(x, y, width, 16);
            // items use same picture for both directions they face
            return new SpriteFrame(sourceRectangle, sourceRectangle);
        }
    }
}
