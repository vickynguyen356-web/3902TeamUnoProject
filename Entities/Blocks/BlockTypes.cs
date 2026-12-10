using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Items;

namespace TeamUno.Mario.Entities.Blocks
{
    internal interface IBlockType
    {
        BlockSprite CreateSprite(bool isUnderground, bool isTopBrick, bool isUnderwater);
        BlockHitResult HitFromBelow(ItemType? contents, bool canBreak, bool isSmall);
    }

    internal sealed class BlockHitResult
    {
        public static readonly BlockHitResult None = new BlockHitResult(null, null, null);

        public IBlockType NextType { get; }
        public string SoundEffect { get; }
        public ItemType? PendingItem { get; }
        public bool BreakBlock { get; }

        public BlockHitResult(
            IBlockType nextType,
            string soundEffect,
            ItemType? pendingItem,
            bool breakBlock = false)
        {
            NextType = nextType;
            SoundEffect = soundEffect;
            PendingItem = pendingItem;
            BreakBlock = breakBlock;
        }
    }

    internal static class BlockType
    {
        public static readonly IBlockType Brick = new BrickBlockType();
        public static readonly IBlockType BowlingReward = new BowlingRewardBlockType();
        public static readonly IBlockType Question = new QuestionBlockType();
        public static readonly IBlockType Used = new UsedBlockType();
        public static readonly IBlockType Ground = new GroundBlockType();
        public static readonly IBlockType Pipe = new PipeBlockType();
        public static readonly IBlockType Solid = new SolidBlockType();
        public static readonly IBlockType Invisible = new InvisibleBlockType();
        public static readonly IBlockType FlagPole = new FlagPoleBlockType();
        public static readonly IBlockType Flag = new FlagBlockType();
        public static readonly IBlockType Empty = new EmptyBlock();
        public static readonly IBlockType Platform = new PlatformBlockType();
        public static readonly IBlockType Vine = new VineBlockType();
        public static readonly IBlockType Tile = new TileBlockType();
        public static readonly IBlockType Spring = new SpringBlockType();
        public static readonly IBlockType Axe = new AxeBlockType();
        public static readonly IBlockType Bridge = new BridgeBlockType();
    }

    internal abstract class BlockTypeBase : IBlockType
    {
        public abstract BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater);

        public virtual BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            return BlockHitResult.None;
        }

        protected static ItemType? ResolveItemContents(ItemType? contents, bool isSmall)
        {
            if (contents == ItemType.FireFlowerMushroom)
            {
                return isSmall ? ItemType.Mushroom : ItemType.FireFlower;
            }

            return contents;
        }

        protected static string GetItemSound(ItemType? contents)
        {
            if (contents == ItemType.BlockCoin)
            {
                return "Audio/SoundEffects/coin";
            }

            return contents.HasValue
                ? "Audio/SoundEffects/item"
                : "Audio/SoundEffects/bump";
        }
    }

    internal class BrickBlockType : BlockTypeBase
    {
        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            return new StaticBlockSprite(BlockSpriteFactory.GetBrickSource(
                isUnderground, isTopBrick, isUnderwater));
        }

        public override BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            if (contents.HasValue)
            {
                return new BlockHitResult(
                    BlockType.Used,
                    contents == ItemType.BlockCoin
                        ? "Audio/SoundEffects/coin"
                        : "Audio/SoundEffects/item",
                    ResolveItemContents(contents, isSmall));
            }

            if (canBreak)
            {
                return new BlockHitResult(
                    null,
                    "Audio/SoundEffects/brick",
                    contents,
                    breakBlock: true);
            }

            return new BlockHitResult(null, "Audio/SoundEffects/bump", null);
        }
    }

    internal sealed class QuestionBlockType : BlockTypeBase
    {
        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            return new QuestionBlockSprite(isUnderground, isUnderwater);
        }

        public override BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            return new BlockHitResult(
                BlockType.Used,
                GetItemSound(contents),
                ResolveItemContents(contents, isSmall));
        }
    }

    internal sealed class InvisibleBlockType : BlockTypeBase
    {
        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            return new StaticBlockSprite(Rectangle.Empty);
        }

        public override BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            return new BlockHitResult(
                BlockType.Used,
                GetItemSound(contents),
                ResolveItemContents(contents, isSmall));
        }
    }

    internal sealed class SolidBlockType : BlockTypeBase
    {
        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            return new StaticBlockSprite(BlockSpriteFactory.GetThemedSource(
                new Rectangle(0, 33, 16, 16), isUnderground, isUnderwater));
        }

        public override BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            return new BlockHitResult(null, "Audio/SoundEffects/bump", null);
        }
    }

    internal abstract class StaticBlockType : BlockTypeBase
    {
        private readonly Rectangle _source;
        private readonly bool _isThemed;
        private readonly bool _themeUnderwater;

        protected StaticBlockType(
            Rectangle source,
            bool isThemed,
            bool themeUnderwater = true)
        {
            _source = source;
            _isThemed = isThemed;
            _themeUnderwater = themeUnderwater;
        }

        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            Rectangle source = _isThemed
                ? BlockSpriteFactory.GetThemedSource(
                    _source,
                    isUnderground,
                    _themeUnderwater && isUnderwater)
                : _source;
            return new StaticBlockSprite(source);
        }
    }

    internal sealed class UsedBlockType : StaticBlockType
    {
        public UsedBlockType()
            : base(new Rectangle(51, 16, 16, 16), true)
        {
        }

        public override BlockHitResult HitFromBelow(
            ItemType? contents,
            bool canBreak,
            bool isSmall)
        {
            return new BlockHitResult(null, "Audio/SoundEffects/bump", null);
        }
    }

    internal sealed class GroundBlockType : StaticBlockType
    {
        public GroundBlockType()
            : base(new Rectangle(0, 16, 16, 16), true, themeUnderwater: false)
        {
        }
    }

    internal sealed class FlagPoleBlockType : StaticBlockType
    {
        public FlagPoleBlockType()
            : base(new Rectangle(0, 600, 16, 176), true)
        {
        }
    }

    internal sealed class PlatformBlockType : StaticBlockType
    {
        public PlatformBlockType()
            : base(BlockSpriteFactory.GetPlatformMiddleSource(), true)
        {
        }
    }

    internal abstract class EmptyBlockType : BlockTypeBase
    {
        public override BlockSprite CreateSprite(
            bool isUnderground,
            bool isTopBrick,
            bool isUnderwater)
        {
            return new StaticBlockSprite(Rectangle.Empty);
        }
    }

    internal sealed class PipeBlockType : EmptyBlockType
    {
    }

    internal sealed class FlagBlockType : EmptyBlockType
    {
    }

    internal sealed class EmptyBlock : EmptyBlockType
    {
    }

    internal sealed class VineBlockType : EmptyBlockType
    {
    }

    internal sealed class TileBlockType : EmptyBlockType
    {
    }

    internal sealed class SpringBlockType : EmptyBlockType
    {
    }

    internal sealed class AxeBlockType : EmptyBlockType
    {
    }

    internal sealed class BridgeBlockType : EmptyBlockType
    {
    }
}
