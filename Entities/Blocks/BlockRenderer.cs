using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Entities.Blocks
{
    internal sealed class BlockRenderer
    {
        private const int DefaultWidth = 48;
        private const int DefaultHeight = 48;
        private const int FlagpoleBaseSize = 48;
        private const float BreakAnimationDurationSeconds = 0.55f;
        private static readonly Rectangle FlagpoleSource = new Rectangle(0, 600, 16, 176);
        private static readonly Rectangle FlagpoleBaseSource = new Rectangle(16, 600, 16, 16);
        private static readonly Rectangle PipeTopSource = new Rectangle(112, 624, 32, 31);
        private static readonly Rectangle PipeBodySource = new Rectangle(112, 656, 32, 32);
        private static readonly Rectangle HorizontalPipeBodySource = new Rectangle(192, 656, 33, 32);
        private static readonly Rectangle HorizontalPipeEndSource = new Rectangle(224, 624, 32, 64);
        private static readonly Rectangle AttachedPipeTopSource = new Rectangle(224, 624, 32, 32);
        private static readonly Rectangle AttachedPipeBodySource = new Rectangle(224, 656, 32, 32);

        private readonly bool _isUnderground;
        private readonly bool _isUnderwater;
        private readonly bool _isTopBrick;
        private readonly bool _isHorizontalPipeAttachment;
        private readonly bool _isPlatformLevel;
        private readonly int? _tileId;
        private readonly int? _usedTileId;

        public BlockRenderer(
            bool isUnderground,
            bool isUnderwater,
            bool isTopBrick,
            bool isHorizontalPipeAttachment,
            bool isPlatformLevel,
            int? tileId,
            int? usedTileId)
        {
            _isUnderground = isUnderground;
            _isUnderwater = isUnderwater;
            _isTopBrick = isTopBrick;
            _isHorizontalPipeAttachment = isHorizontalPipeAttachment;
            _isPlatformLevel = isPlatformLevel;
            _tileId = tileId;
            _usedTileId = usedTileId;
        }

        public void Draw(
            SpriteBatch spriteBatch,
            Texture2D blockTexture,
            Texture2D tileSheetTexture,
            IBlockType type,
            BlockSprite sprite,
            Rectangle bounds,
            int height,
            bool isBreaking,
            float breakAnimationElapsed,
            Vector2[] debrisPositions)
        {
            if (blockTexture == null)
            {
                return;
            }

            if (isBreaking)
            {
                DrawBrickDebris(
                    spriteBatch,
                    blockTexture,
                    tileSheetTexture,
                    bounds,
                    breakAnimationElapsed,
                    debrisPositions);
                return;
            }

            if (type == BlockType.Vine)
            {
                DrawVine(spriteBatch, tileSheetTexture ?? blockTexture, bounds, height);
                return;
            }

            if (type == BlockType.Tile || type == BlockType.Invisible)
            {
                return;
            }

            if (type == BlockType.Flag || type == BlockType.Pipe)
            {
                return;
            }

            if (type == BlockType.Platform)
            {
                if (!TryDrawReferencePlatform(spriteBatch, tileSheetTexture, bounds, height))
                {
                    DrawPlatform(spriteBatch, blockTexture, bounds, height);
                }

                return;
            }

            if (type == BlockType.Spring)
            {
                DrawSpring(spriteBatch, tileSheetTexture, bounds);
                return;
            }

            if (type == BlockType.FlagPole && tileSheetTexture != null)
            {
                DrawFlagpole(spriteBatch, tileSheetTexture, bounds);
                return;
            }

            if (type != BlockType.FlagPole
                && TryDrawReferenceTile(spriteBatch, tileSheetTexture, type, sprite, bounds))
            {
                return;
            }

            if (type == BlockType.FlagPole)
            {
                Rectangle pole = new Rectangle(
                    bounds.X,
                    bounds.Y,
                    bounds.Width,
                    Math.Max(0, height - FlagpoleBaseSize));
                Rectangle poleBase = new Rectangle(
                    bounds.Center.X - FlagpoleBaseSize / 2,
                    bounds.Bottom - FlagpoleBaseSize,
                    FlagpoleBaseSize,
                    FlagpoleBaseSize);
                spriteBatch.Draw(blockTexture, pole, FlagpoleSource, Color.White);
                spriteBatch.Draw(blockTexture, poleBase, FlagpoleBaseSource, Color.White);
                return;
            }

            Rectangle sourceRectangle = sprite.GetSourceRectangle();
            if (sourceRectangle == Rectangle.Empty)
            {
                return;
            }

            spriteBatch.Draw(blockTexture, bounds, sourceRectangle, Color.White);
        }

        private void DrawFlagpole(SpriteBatch spriteBatch, Texture2D tileSheetTexture, Rectangle bounds)
        {
            int topTileId = _tileId ?? 101;
            int bodyTileId = topTileId;
            if (BlockTileIds.GetReferenceBlockId(topTileId) == 101)
            {
                bodyTileId += 48;
            }

            for (int offset = 0; offset < bounds.Height; offset += DefaultHeight)
            {
                int tileId = bodyTileId;
                if (offset == 0)
                {
                    tileId = topTileId;
                }
                Rectangle destination = new Rectangle(bounds.Left, bounds.Top + offset,
                    bounds.Width, Math.Min(DefaultHeight, bounds.Height - offset));
                spriteBatch.Draw(tileSheetTexture, destination, LevelTile.GetSourceRectangle(tileId), Color.White);
            }
        }

        private void DrawSpring(
            SpriteBatch spriteBatch,
            Texture2D tileSheetTexture,
            Rectangle bounds)
        {
            if (tileSheetTexture == null || !_tileId.HasValue)
            {
                return;
            }

            const int SourceTileColumns = 48;
            for (int row = 0; row < 2; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    int tileId = _tileId.Value + row * SourceTileColumns + column;
                    Rectangle destination = new Rectangle(
                        bounds.Left + column * DefaultWidth,
                        bounds.Top + row * DefaultHeight,
                        DefaultWidth,
                        DefaultHeight);
                    spriteBatch.Draw(
                        tileSheetTexture,
                        destination,
                        LevelTile.GetSourceRectangle(tileId),
                        Color.White);
                }
            }
        }

        private void DrawVerticalPipe(
            SpriteBatch spriteBatch,
            Texture2D blockTexture,
            Rectangle bounds)
        {
            const int SourceSegmentHeight = DefaultHeight * 2;
            int destinationY = bounds.Top;
            bool isTopSegment = true;
            while (destinationY < bounds.Bottom)
            {
                int sliceHeight = Math.Min(SourceSegmentHeight, bounds.Bottom - destinationY);
                Rectangle source;
                if (isTopSegment)
                {
                    source = _isHorizontalPipeAttachment ? AttachedPipeTopSource : PipeTopSource;
                }
                else
                {
                    source = _isHorizontalPipeAttachment ? AttachedPipeBodySource : PipeBodySource;
                    if (sliceHeight < SourceSegmentHeight)
                    {
                        source.Height = source.Height * sliceHeight / SourceSegmentHeight;
                    }
                }

                source = BlockSpriteFactory.GetThemedSource(source, _isUnderground, _isUnderwater);
                spriteBatch.Draw(
                    blockTexture,
                    new Rectangle(bounds.Left, destinationY, bounds.Width, sliceHeight),
                    source,
                    Color.White);
                destinationY += sliceHeight;
                isTopSegment = false;
            }
        }

        private void DrawHorizontalPipe(
            SpriteBatch spriteBatch,
            Texture2D blockTexture,
            Rectangle bounds,
            int height)
        {
            int attachedWidth = bounds.Width > DefaultWidth * 2
                ? DefaultWidth * 2
                : Math.Min(DefaultWidth, bounds.Width);
            Rectangle bodyDestination = new Rectangle(
                bounds.Left, bounds.Top, attachedWidth, height);
            spriteBatch.Draw(
                blockTexture,
                bodyDestination,
                BlockSpriteFactory.GetThemedSource(
                    HorizontalPipeBodySource, _isUnderground, _isUnderwater),
                Color.White);

            if (bounds.Width <= DefaultWidth * 2)
            {
                int endWidth = bounds.Width - attachedWidth;
                if (endWidth <= 0)
                {
                    return;
                }

                spriteBatch.Draw(
                    blockTexture,
                    new Rectangle(bounds.Right - endWidth, bounds.Top, endWidth, height),
                    BlockSpriteFactory.GetThemedSource(
                        HorizontalPipeEndSource, _isUnderground, _isUnderwater),
                    Color.White);
            }
        }

        private void DrawPlatform(
            SpriteBatch spriteBatch,
            Texture2D blockTexture,
            Rectangle bounds,
            int height)
        {
            int segmentWidth = Math.Min(DefaultWidth, bounds.Width);
            if (bounds.Width <= DefaultWidth)
            {
                spriteBatch.Draw(
                    blockTexture,
                    bounds,
                    BlockSpriteFactory.GetPlatformSource(1, _isUnderground, _isUnderwater),
                    Color.White);
                return;
            }

            int x = bounds.Left;
            int remainingWidth = bounds.Width;
            spriteBatch.Draw(
                blockTexture,
                new Rectangle(x, bounds.Top, segmentWidth, height),
                BlockSpriteFactory.GetPlatformSource(0, _isUnderground, _isUnderwater),
                Color.White);
            x += segmentWidth;
            remainingWidth -= segmentWidth;

            while (remainingWidth > segmentWidth)
            {
                spriteBatch.Draw(
                    blockTexture,
                    new Rectangle(x, bounds.Top, segmentWidth, height),
                    BlockSpriteFactory.GetPlatformSource(1, _isUnderground, _isUnderwater),
                    Color.White);
                x += segmentWidth;
                remainingWidth -= segmentWidth;
            }

            spriteBatch.Draw(
                blockTexture,
                new Rectangle(x, bounds.Top, remainingWidth, height),
                BlockSpriteFactory.GetPlatformSource(2, _isUnderground, _isUnderwater),
                Color.White);
        }

        private void DrawBrickDebris(
            SpriteBatch spriteBatch,
            Texture2D blockTexture,
            Texture2D tileSheetTexture,
            Rectangle bounds,
            float breakAnimationElapsed,
            Vector2[] debrisPositions)
        {
            int fragmentWidth = bounds.Width / 2;
            int fragmentHeight = bounds.Height / 2;
            float opacity = 1f - breakAnimationElapsed / BreakAnimationDurationSeconds;
            bool useTileSheet = _tileId.HasValue && tileSheetTexture != null;
            Rectangle brickSource = useTileSheet
                ? LevelTile.GetSourceRectangle(_tileId.Value)
                : BlockSpriteFactory.GetBrickSource(_isUnderground, _isTopBrick, _isUnderwater);

            for (int index = 0; index < debrisPositions.Length; index++)
            {
                int column = index % 2;
                int row = index / 2;
                Rectangle source = new Rectangle(
                    brickSource.X + column * 8,
                    brickSource.Y + row * 8,
                    8,
                    8);
                Rectangle destination = new Rectangle(
                    (int)debrisPositions[index].X,
                    (int)debrisPositions[index].Y,
                    fragmentWidth,
                    fragmentHeight);
                spriteBatch.Draw(
                    useTileSheet ? tileSheetTexture : blockTexture,
                    destination,
                    source,
                    Color.White * opacity);
            }
        }

        private bool TryDrawReferenceTile(
            SpriteBatch spriteBatch,
            Texture2D tileSheetTexture,
            IBlockType type,
            BlockSprite sprite,
            Rectangle bounds)
        {
            if (tileSheetTexture == null || !_tileId.HasValue)
            {
                return false;
            }

            int tileId;
            if (type == BlockType.Used && _usedTileId.HasValue)
            {
                tileId = _usedTileId.Value;
            }
            else if (type == BlockType.Used && _tileId.HasValue)
            {
                int? paletteUsedTileId = BlockTileIds.GetUsedTileId(_tileId.Value);
                if (!paletteUsedTileId.HasValue)
                {
                    return false;
                }

                tileId = paletteUsedTileId.Value;
            }
            else if (type == BlockType.Question)
            {
                tileId = _tileId.Value + sprite.FrameIndex;
            }
            else if (type == BlockType.Brick
                || type == BlockType.Axe
                || type == BlockType.Bridge)
            {
                tileId = _tileId.Value;
            }
            else
            {
                return false;
            }

            spriteBatch.Draw(
                tileSheetTexture,
                bounds,
                LevelTile.GetSourceRectangle(tileId),
                Color.White);
            return true;
        }

        private bool TryDrawReferencePlatform(
            SpriteBatch spriteBatch,
            Texture2D tileSheetTexture,
            Rectangle bounds,
            int height)
        {
            if (tileSheetTexture == null || !_tileId.HasValue)
            {
                return false;
            }

            if (_isPlatformLevel)
            {
                for (int segment = 0; segment < 3; segment++)
                {
                    int destinationX = bounds.Left + segment * DefaultWidth;
                    int width = Math.Min(DefaultWidth, bounds.Right - destinationX);
                    LevelTile.Draw(
                        spriteBatch,
                        tileSheetTexture,
                        new Rectangle(destinationX, bounds.Top, width, DefaultHeight),
                        _tileId.Value + segment,
                        Color.White);
                }

                return true;
            }

            int segmentCount = (bounds.Width + DefaultWidth - 1) / DefaultWidth;
            for (int segment = 0; segment < segmentCount; segment++)
            {
                int segmentX = bounds.Left + segment * DefaultWidth;
                int width = Math.Min(DefaultWidth, bounds.Right - segmentX);
                LevelTile.Draw(
                    spriteBatch,
                    tileSheetTexture,
                    new Rectangle(segmentX, bounds.Top, width, height),
                    _tileId.Value + segment,
                    Color.White);
            }

            return true;
        }

        private static void DrawVine(
            SpriteBatch spriteBatch,
            Texture2D vineTexture,
            Rectangle bounds,
            int height)
        {
            int segmentCount = (height + DefaultHeight - 1) / DefaultHeight;
            for (int segment = 0; segment < segmentCount; segment++)
            {
                int destinationY = bounds.Top + segment * DefaultHeight;
                int segmentHeight = Math.Min(DefaultHeight, bounds.Bottom - destinationY);
                int tileId = segment == 0 ? 100 : 148;
                spriteBatch.Draw(
                    vineTexture,
                    new Rectangle(bounds.Left, destinationY, bounds.Width, segmentHeight),
                    LevelTile.GetSourceRectangle(tileId),
                    Color.White);
            }
        }
    }
}
