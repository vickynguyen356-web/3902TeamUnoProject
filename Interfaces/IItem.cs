using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TeamUno.Mario.Interfaces
{
    internal interface IItem : ICollidable
    {
        Vector2 Position
        {
            get;
        }

        bool IsExpired
        {
            get;
        }

        bool IsEmergingFromBlock { get; }
        Vector2 CurrentVelocity { get; }
        void ApplyMotion(Vector2 position, Vector2 velocity);
        void StartEmergingFromBlock(Rectangle blockBounds);
        void Expire();

        void Update(GameTime gameTime);
        void Draw(SpriteBatch spriteBatch);
    }
}
