using Microsoft.Xna.Framework;
using TeamUno.Mario.Entities.Sprites;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Entities.Items
{
    internal class Mushroom : Item
    {
        // start moving to the right
        private const float MoveSpeed = 60f;
        private const float Gravity = 1500f;

        public Mushroom(Vector2 position, ISprite sprite)
            : this(position, sprite, ItemSpriteFactory.CreateMushroomAnimation())
        {
        }

        protected Mushroom(Vector2 position, ISprite sprite, SpriteAnimation animation)
            : base(position, sprite, animation)
        {
            Velocity = new Vector2(MoveSpeed, 0f);
        }

        public override void Update(GameTime gameTime)
        {
            if (UpdateEmergence(gameTime))
            {
                return;
            }

            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            elapsedSeconds = System.Math.Min(elapsedSeconds, MaximumElapsedSeconds);
            Velocity.Y = Velocity.Y + Gravity * elapsedSeconds;
            // use the current velocity since a collision can change it
            Position = Position + Velocity * elapsedSeconds;
            // update the animation too
            base.Update(gameTime);
        }
    }
}
