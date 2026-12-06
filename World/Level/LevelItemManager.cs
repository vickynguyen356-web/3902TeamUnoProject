using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.Entities.Items;

namespace TeamUno.Mario.World
{
    internal static class LevelItemManager
    {
        public static void Update(
            GameTime gameTime,
            LevelDefinition definition,
            IList<IItem> items,
            Rectangle? playerBounds)
        {
            for (int index = items.Count - 1; index >= 0; index--)
            {
                IItem item = items[index];
                if (!item.IsExpired)
                {
                    if (item is DecoyCoin decoy
                        && playerBounds.HasValue
                        && !item.IsEmergingFromBlock)
                    {
                        decoy.TryJumpAway(playerBounds.Value, definition.Width);
                    }

                    item.Update(gameTime);
                }

                if (LevelBounds.IsOutsideLevel(item.Bounds, definition))
                {
                    item.Expire();
                }

                if (item.IsExpired)
                {
                    items.RemoveAt(index);
                }
            }
        }
    }
}
