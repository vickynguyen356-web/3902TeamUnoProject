using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace TeamUno.Mario.Audio
{
    internal class ContentCache<T> where T : class
    {
        private readonly Dictionary<string, T> _items = new Dictionary<string, T>();
        private readonly ContentManager _content;

        public ContentCache(ContentManager content)
        {
            _content = content;
        }

        // returns null if asset doesn't exist
        public T TryGet(string name)
        {
            if (_items.TryGetValue(name, out T item))
            {
                return item;
            }

            try
            {
                item = _content.Load<T>(name);
            }
            catch (ContentLoadException)
            {
                return null;
            }

            _items[name] = item;
            return item;
        }
    }
}