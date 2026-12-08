using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Globalization;
using System.Collections.Generic;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Interfaces;
using System;

namespace TeamUno.Mario.World
{
    internal class GameRenderer : IDisposable
    {
        private const float UnderwaterOpacity = 0.82f;
        private const float SlowdownNoticeSeconds = 1.5f;
        private const float EmojiLifetimeSeconds = 2.8f;
        private const int MaximumVisibleEmojis = 4;
        private const int EmojiSpriteSheetColumns = 4;
        private const int EmojiSpriteSheetRows = 3;
        private const int EmojiDisplayWidth = 104;
        private const int EmojiDisplayHeight = 100;

        // Fallback frame used for the jumpscare until the dedicated huge artwork exists.
        // Add Content/Sprites/BowserJumpscare.png and load it as "Sprites/BowserJumpscare".
        private static readonly Rectangle BowserJumpscareFallbackSource =
            new Rectangle(16, 351, 32, 32);

        private readonly Texture2D _titleBackgroundTexture;
        private readonly Texture2D _blockTexture;
        private readonly Texture2D _tileSheetTexture;
        private readonly Texture2D _enemyTexture;
        private readonly Texture2D _bowserJumpscareTexture;
        private readonly Texture2D _emojiSpriteSheet;
        private readonly Texture2D _pixel;
        private readonly GraphicsDevice _graphicsDevice;
        private readonly Effect _worldVisualEffect;
        private readonly Random _random = new Random();
        private readonly List<ScreenEmoji> _screenEmojis = new List<ScreenEmoji>();
        private RenderTarget2D _worldRenderTarget;
        private float _lastEmojiElapsedSeconds;
        private float _emojiSpawnElapsedSeconds;
        private bool _emojiOverlayActive;

        private sealed class ScreenEmoji
        {
            public Vector2 Position { get; }
            public int Type { get; }
            public float Age { get; set; }

            public ScreenEmoji(Vector2 position, int type)
            {
                Position = position;
                Type = type;
            }
        }

        public GameRenderer(
            GraphicsDevice graphicsDevice,
            Texture2D titleBackgroundTexture,
            Texture2D blockTexture,
            Texture2D tileSheetTexture,
            Texture2D enemyTexture,
            Texture2D bowserJumpscareTexture,
            Texture2D emojiSpriteSheet,
            Effect worldVisualEffect)
        {
            ArgumentNullException.ThrowIfNull(graphicsDevice);
            ArgumentNullException.ThrowIfNull(emojiSpriteSheet);
            ArgumentNullException.ThrowIfNull(worldVisualEffect);

            _graphicsDevice = graphicsDevice;
            _titleBackgroundTexture = titleBackgroundTexture;
            _blockTexture = blockTexture;
            _tileSheetTexture = tileSheetTexture;
            _enemyTexture = enemyTexture;
            _bowserJumpscareTexture = bowserJumpscareTexture;
            _emojiSpriteSheet = emojiSpriteSheet;
            _worldVisualEffect = worldVisualEffect;
            _pixel = new Texture2D(graphicsDevice, 1, 1);
            _pixel.SetData(new Color[] { Color.White });
        }

        public void Draw(
            SpriteBatch spriteBatch,
            GameSession session,
            MenuScreen menu,
            SpriteFont font,
            Rectangle viewport)
        {
            UpdateEmojiOverlays(session, viewport);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawBackground(
                spriteBatch,
                viewport,
                isTitleScreen: session.State == GameSessionState.Title,
                backgroundColor: session.BackgroundColor);
            spriteBatch.End();

            if (session.State != GameSessionState.Title)
            {
                if (session.DeepFry.Intensity > 0f)
                {
                    DrawWorldWithScreenEffects(spriteBatch, session, viewport);
                }
                else
                {
                    SetWorldEffectParameters(session, viewport, 0f);
                    spriteBatch.Begin(
                        samplerState: SamplerState.PointClamp,
                        transformMatrix: GetWorldTransform(session),
                        effect: _worldVisualEffect);
                    DrawWorld(spriteBatch, session, viewport);
                    spriteBatch.End();
                }
            }

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawHud(spriteBatch, session, menu, font, viewport);
            DrawTransitionOverlay(spriteBatch, session, viewport);
            if (session.State == GameSessionState.Playing)
            {
                DrawSlowdownNotice(spriteBatch, session, font);
                DrawBowserJumpscare(spriteBatch, session.Level.Jumpscare, viewport);
            }
            spriteBatch.End();
        }

        private void DrawWorldWithScreenEffects(
            SpriteBatch spriteBatch,
            GameSession session,
            Rectangle viewport)
        {
            EnsureRenderTarget(viewport.Width, viewport.Height);
            _graphicsDevice.SetRenderTarget(_worldRenderTarget);
            try
            {
                _graphicsDevice.Clear(session.BackgroundColor);
                SetWorldEffectParameters(session, viewport, 0f);
                spriteBatch.Begin(
                    samplerState: SamplerState.PointClamp,
                    transformMatrix: GetWorldTransform(session),
                    effect: _worldVisualEffect);
                DrawWorld(spriteBatch, session, viewport);
                spriteBatch.End();
            }
            finally
            {
                _graphicsDevice.SetRenderTarget(null);
            }

            SetScreenEffectParameters(session, viewport);
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp,
                effect: _worldVisualEffect);
            spriteBatch.Draw(_worldRenderTarget, viewport, Color.White);
            spriteBatch.End();
            _worldVisualEffect.Parameters["ScreenPass"].SetValue(0f);
        }

        private void EnsureRenderTarget(int width, int height)
        {
            if (_worldRenderTarget != null
                && _worldRenderTarget.Width == width
                && _worldRenderTarget.Height == height)
            {
                return;
            }

            _worldRenderTarget?.Dispose();
            _worldRenderTarget = new RenderTarget2D(
                _graphicsDevice,
                width,
                height,
                false,
                SurfaceFormat.Color,
                DepthFormat.None);
        }

        private void DrawBackground(
            SpriteBatch spriteBatch,
            Rectangle viewport,
            bool isTitleScreen,
            Color backgroundColor)
        {
            if (isTitleScreen)
            {
                spriteBatch.Draw(_titleBackgroundTexture, viewport, Color.White * 0.45f);
                return;
            }

            spriteBatch.Draw(_pixel, viewport, backgroundColor);
        }

        private void DrawWorld(SpriteBatch spriteBatch, GameSession session, Rectangle viewport)
        {
            float cameraLeft = session.Camera.Position.X;
            DrawTiles(
                spriteBatch,
                session.Level.Definition.BackgroundTiles,
                cameraLeft,
                viewport.Width);

            if (session.IsUnderwater)
            {
                Rectangle water = new Rectangle(0, 0, session.Level.Definition.Width, session.Level.Definition.Height);
                spriteBatch.Draw(
                    _pixel,
                    water,
                    new Color(16, 64, 144) * UnderwaterOpacity);
            }

            Rectangle pulleySource = LevelTile.GetSourceRectangle(391);
            foreach (Rectangle rope in session.Level.PulleyRopes)
            {
                spriteBatch.Draw(_tileSheetTexture, rope, pulleySource, Color.White);
            }

            foreach (IEnemy enemy in session.Level.Enemies)
            {
                if (enemy is PiranhaPlant { IsThrown: false })
                {
                    enemy.Draw(spriteBatch);
                }
            }

            foreach (IItem item in session.Level.Items)
            {
                if (item.IsEmergingFromBlock)
                {
                    item.Draw(spriteBatch);
                }
            }

            DrawTiles(
                spriteBatch,
                session.Level.Definition.ForegroundTiles,
                cameraLeft,
                viewport.Width);

            spriteBatch.End();
            SetWorldEffectParameters(session, viewport, session.DeepFry.Intensity);
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp,
                transformMatrix: GetWorldTransform(session),
                effect: _worldVisualEffect);
            foreach (IBlock block in session.Level.Blocks)
            {
                if (block.Type == BlockType.Flag)
                {
                    spriteBatch.Draw(
                        _tileSheetTexture,
                        block.Bounds,
                        LevelTile.GetSourceRectangle(152),
                        Color.White);
                }
                else
                {
                    block.Draw(spriteBatch, _blockTexture, _tileSheetTexture);
                }
            }
            spriteBatch.End();

            SetWorldEffectParameters(session, viewport, 0f);
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp,
                transformMatrix: GetWorldTransform(session),
                effect: _worldVisualEffect);
            foreach (IEnemy enemy in session.Level.Enemies)
            {
                if (enemy is not PiranhaPlant { IsThrown: false })
                {
                    enemy.Draw(spriteBatch);
                }
            }

            session.Player.Draw(spriteBatch);

            foreach (IItem item in session.Level.Items)
            {
                if (!item.IsEmergingFromBlock)
                {
                    item.Draw(spriteBatch);
                }
            }

            foreach (IProjectile projectile in session.Level.Projectiles)
            {
                projectile.Draw(spriteBatch);
            }

            DrawTiles(
                spriteBatch,
                session.Level.Definition.AboveForegroundTiles,
                cameraLeft,
                viewport.Width);
        }

        private void SetWorldEffectParameters(
            GameSession session,
            Rectangle viewport,
            float blockEffect)
        {
            _worldVisualEffect.Parameters["Intensity"].SetValue(session.DeepFry.Intensity);
            _worldVisualEffect.Parameters["TintColor"].SetValue(new Vector3(1f, 0.55f, 0.25f));
            _worldVisualEffect.Parameters["BlockEffect"].SetValue(blockEffect);
            _worldVisualEffect.Parameters["TimeSeconds"].SetValue(session.DeepFry.ElapsedSeconds);
            _worldVisualEffect.Parameters["ScreenPass"].SetValue(0f);
            _worldVisualEffect.Parameters["FisheyeIntensity"].SetValue(0f);
            _worldVisualEffect.Parameters["BlurIntensity"].SetValue(0f);
            _worldVisualEffect.Parameters["ViewportSize"].SetValue(
                new Vector2(viewport.Width, viewport.Height));
            Matrix projection = Matrix.CreateOrthographicOffCenter(
                0f,
                viewport.Width,
                viewport.Height,
                0f,
                0f,
                -1f);
            _worldVisualEffect.Parameters["MatrixTransform"].SetValue(
                GetWorldTransform(session) * projection);
        }

        private void SetScreenEffectParameters(GameSession session, Rectangle viewport)
        {
            _worldVisualEffect.Parameters["Intensity"].SetValue(0f);
            _worldVisualEffect.Parameters["TintColor"].SetValue(new Vector3(1f, 1f, 1f));
            _worldVisualEffect.Parameters["BlockEffect"].SetValue(0f);
            _worldVisualEffect.Parameters["TimeSeconds"].SetValue(session.DeepFry.ElapsedSeconds);
            _worldVisualEffect.Parameters["ScreenPass"].SetValue(1f);
            _worldVisualEffect.Parameters["FisheyeIntensity"].SetValue(session.DeepFry.Intensity);
            _worldVisualEffect.Parameters["BlurIntensity"].SetValue(session.DeepFry.Intensity);
            _worldVisualEffect.Parameters["ViewportSize"].SetValue(
                new Vector2(viewport.Width, viewport.Height));
            _worldVisualEffect.Parameters["MatrixTransform"].SetValue(
                Matrix.CreateOrthographicOffCenter(
                    0f,
                    viewport.Width,
                    viewport.Height,
                    0f,
                    0f,
                    -1f));
        }

        private static Matrix GetWorldTransform(GameSession session)
        {
            float intensity = session.DeepFry.Intensity;
            float elapsedSeconds = session.DeepFry.ElapsedSeconds;
            Vector2 cameraPosition = session.Camera.Position;
            float horizontalOffset = (float)Math.Sin(elapsedSeconds * 2.4f) * intensity * 20f;
            float verticalOffset = (float)Math.Sin(elapsedSeconds * 1.7f) * intensity * 12f;
            return Matrix.CreateTranslation(
                -cameraPosition.X + horizontalOffset,
                -cameraPosition.Y + verticalOffset,
                0f);
        }

        private void DrawTiles(
            SpriteBatch spriteBatch,
            IReadOnlyList<LevelTile> tiles,
            float cameraLeft,
            int viewportWidth)
        {
            float cameraRight = cameraLeft + viewportWidth;
            foreach (LevelTile tile in tiles)
            {
                if (tile.Bounds.Right <= cameraLeft || tile.Bounds.Left >= cameraRight)
                {
                    continue;
                }

                spriteBatch.Draw(_tileSheetTexture, tile.Bounds, tile.SourceRectangle, Color.White);
            }
        }

        private static void DrawSlowdownNotice(SpriteBatch spriteBatch, GameSession session, SpriteFont font)
        {
            if (!session.Player.IsSlowedByItem || session.Player.SlowdownElapsedSeconds >= SlowdownNoticeSeconds)
            {
                return;
            }

            Rectangle bounds = session.Player.Bounds;
            Vector2 aboveMario = new Vector2(bounds.Center.X, bounds.Top - font.LineSpacing - 8);
            Vector2 screenPosition = Vector2.Transform(aboveMario, GetWorldTransform(session));
            DrawCenteredText(spriteBatch, font, "Slowed!", (int)screenPosition.X, (int)screenPosition.Y, Color.Gold);
        }

        private void DrawHud(SpriteBatch spriteBatch, GameSession session, MenuScreen menu, SpriteFont font, Rectangle viewport)
        {
            if (session.State == GameSessionState.Title)
            {
                DrawTitleScreen(spriteBatch, font, viewport);
                return;
            }

            string lives = session.Progress.Lives.ToString(CultureInfo.InvariantCulture);
            if (session.Progress.InfiniteLives)
            {
                lives = "Unlimited";
                if (session.Progress.HasLostLifeFromItem)
                {
                    lives += " (-1 item)";
                }
            }
            string progress = "Area: " + session.Level.Definition.Id
                + "     Score: " + session.Progress.Score.ToString("D6", CultureInfo.InvariantCulture)
                + "     Coins: " + session.Progress.Coins + " / 100"
                + "     Lives: " + lives
                + "     Time: " + session.TimeRemaining.ToString("D3", CultureInfo.InvariantCulture);
            string controls = "Move: A/D or arrows   Sprint: Shift/RT   Jump: W/Space or Pad A   Fire: Z/N or Pad X   Pipe: Down/B   Pause: Esc/Start";
            if (session.Level.Definition.Trolls.Enabled)
            {
                progress += "     Heat: " + session.DeepFryStage + "/3";
            }
            int panelHeight = 66;
            if (session.Level.Definition.Id == "test")
            {
                panelHeight = 94;
            }
            Rectangle hudPanel = new Rectangle(12, 10, viewport.Width - 24, panelHeight);
            spriteBatch.Draw(_pixel, hudPanel, Color.Black * 0.62f);
            DrawText(spriteBatch, font, progress, new Vector2(24, 14));
            DrawText(spriteBatch, font, controls, new Vector2(24, 42));

            if (session.IsUnderwater)
            {
                DrawText(spriteBatch, font, "Underwater: press jump repeatedly to swim upward", new Vector2(24, 80));
            }
            if (session.Level.Definition.Id == "test")
            {
                string spots = "F3: blocks   F4: items   F5: shells   F6: Bowser   F7: pipes   F9: gap   |   Repeat a key to reload";
                DrawText(spriteBatch, font, spots, new Vector2(24, 70));
            }

            DrawFloatingTexts(spriteBatch, font, session, viewport);
            DrawEmojiOverlays(spriteBatch);

            if (session.State == GameSessionState.Menu)
            {
                DrawMenu(spriteBatch, font, menu, viewport);
                return;
            }

            if (session.State == GameSessionState.Won)
            {
                string title = "COURSE CLEAR!";
                string ending = "You completed every area.";
                if (session.Level.Definition.IsSecretEnding)
                {
                    title = "SECRET ENDING";
                    ending = "You escaped the deep-fried cave!";
                }
                spriteBatch.Draw(_pixel, viewport, Color.Black * 0.62f);
                DrawEndScreen(spriteBatch, font, viewport,
                    title, ending,
                    "Score: " + session.Progress.Score + "     Time: " + session.TimeRemaining,
                    "A / Enter / R: replay     Back / Q: quit");
                return;
            }

            if (session.State == GameSessionState.GameOver)
            {
                spriteBatch.Draw(_pixel, viewport, Color.Black * 0.62f);
                DrawEndScreen(spriteBatch, font, viewport,
                    "GAME OVER", "Your adventure has ended.",
                    "A / Enter / R: try again", "Back / Q: quit");
                return;
            }

            string message;
            switch (session.State)
            {
                case GameSessionState.Dying:
                    message = "You died";
                    break;
                case GameSessionState.FinishingLevel:
                    message = "Level clear!";
                    break;
                case GameSessionState.GameOver:
                    message = "Game over\nR to try again";
                    break;
                case GameSessionState.Won:
                    message = "You win!\nR to play again";
                    break;
                default:
                    return;
            }

            Vector2 messageSize = font.MeasureString(message);
            Vector2 messagePosition = new Vector2(
                viewport.Center.X - messageSize.X / 2f,
                viewport.Center.Y - messageSize.Y / 2f);
            DrawText(spriteBatch, font, message, messagePosition);
        }

        private static void DrawFloatingTexts(
            SpriteBatch spriteBatch,
            SpriteFont font,
            GameSession session,
            Rectangle viewport)
        {
            const float FloatingTextScale = 2f;
            if (session.Level.HasBowser && !session.Level.IsBowserDefeated)
            {
                return;
            }

            Vector2 cameraPosition = session.Camera.Position;
            foreach (FloatingTextSpawnDefinition floatingText in session.Level.Definition.FloatingTexts)
            {
                Vector2 screenPosition = floatingText.Position - cameraPosition;
                Vector2 textSize = font.MeasureString(floatingText.Text) * FloatingTextScale;
                if (screenPosition.X + textSize.X < 0f || screenPosition.X > viewport.Width
                    || screenPosition.Y + textSize.Y < 0f || screenPosition.Y > viewport.Height)
                {
                    continue;
                }

                spriteBatch.DrawString(
                    font,
                    floatingText.Text,
                    screenPosition + new Vector2(2f, 2f),
                    Color.Black,
                    0f,
                    Vector2.Zero,
                    FloatingTextScale,
                    SpriteEffects.None,
                    0f);
                spriteBatch.DrawString(
                    font,
                    floatingText.Text,
                    screenPosition,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    FloatingTextScale,
                    SpriteEffects.None,
                    0f);
            }
        }

        private void UpdateEmojiOverlays(GameSession session, Rectangle viewport)
        {
            float intensity = session.DeepFry.Intensity;
            if (session.State != GameSessionState.Playing || intensity <= 0f)
            {
                _screenEmojis.Clear();
                _emojiSpawnElapsedSeconds = 0f;
                _emojiOverlayActive = false;
                _lastEmojiElapsedSeconds = session.DeepFry.ElapsedSeconds;
                return;
            }

            float elapsedSeconds = Math.Max(
                0f,
                session.DeepFry.ElapsedSeconds - _lastEmojiElapsedSeconds);
            _lastEmojiElapsedSeconds = session.DeepFry.ElapsedSeconds;
            if (!_emojiOverlayActive)
            {
                SpawnEmoji(viewport);
                _emojiOverlayActive = true;
            }

            _emojiSpawnElapsedSeconds += elapsedSeconds;
            float spawnInterval = 2.5f - intensity;
            while (_emojiSpawnElapsedSeconds >= spawnInterval)
            {
                _emojiSpawnElapsedSeconds -= spawnInterval;
                SpawnEmoji(viewport);
            }

            for (int index = _screenEmojis.Count - 1; index >= 0; index--)
            {
                ScreenEmoji emoji = _screenEmojis[index];
                emoji.Age += elapsedSeconds;
                if (emoji.Age >= EmojiLifetimeSeconds)
                {
                    _screenEmojis.RemoveAt(index);
                }
            }
        }

#pragma warning disable CA5394 // Cosmetic screen placement does not require cryptographic randomness.
        private void SpawnEmoji(Rectangle viewport)
        {
            if (_screenEmojis.Count >= MaximumVisibleEmojis)
            {
                return;
            }

            int minimumX = viewport.Left + 24;
            int maximumX = Math.Max(minimumX, viewport.Right - EmojiDisplayWidth - 24);
            int minimumY = viewport.Top + 100;
            int maximumY = Math.Max(minimumY, viewport.Bottom - EmojiDisplayHeight - 24);
            int x = _random.Next(minimumX, maximumX + 1);
            int y = _random.Next(minimumY, maximumY + 1);
            _screenEmojis.Add(new ScreenEmoji(
                new Vector2(x, y),
                _random.Next(EmojiSpriteSheetColumns * EmojiSpriteSheetRows)));
        }
#pragma warning restore CA5394

        private void DrawEmojiOverlays(SpriteBatch spriteBatch)
        {
            foreach (ScreenEmoji emoji in _screenEmojis)
            {
                float fadeIn = Math.Clamp(emoji.Age / 0.2f, 0f, 1f);
                float fadeOut = Math.Clamp(
                    (EmojiLifetimeSeconds - emoji.Age) / 0.45f,
                    0f,
                    1f);
                float opacity = fadeIn * fadeOut * 0.88f;
                Vector2 position = emoji.Position
                    + new Vector2((float)Math.Sin(emoji.Age * 3f) * 3f, -emoji.Age * 8f);
                int sourceWidth = _emojiSpriteSheet.Width / EmojiSpriteSheetColumns;
                int sourceHeight = _emojiSpriteSheet.Height / EmojiSpriteSheetRows;
                Rectangle source = new Rectangle(
                    (emoji.Type % EmojiSpriteSheetColumns) * sourceWidth,
                    (emoji.Type / EmojiSpriteSheetColumns) * sourceHeight,
                    sourceWidth,
                    sourceHeight);
                Rectangle destination = new Rectangle(
                    (int)position.X,
                    (int)position.Y,
                    EmojiDisplayWidth,
                    EmojiDisplayHeight);
                spriteBatch.Draw(
                    _emojiSpriteSheet,
                    destination,
                    source,
                    Color.White * opacity);
            }
        }

        private void DrawTransitionOverlay(SpriteBatch spriteBatch, GameSession session, Rectangle viewport)
        {
            if (session.State == GameSessionState.PipeTransition && session.PipeTransitionOpacity > 0f)
            {
                spriteBatch.Draw(_pixel, viewport, Color.Black * session.PipeTransitionOpacity);
            }
        }

        private void DrawBowserJumpscare(SpriteBatch spriteBatch, BowserJumpscare jumpscare, Rectangle viewport)
        {
            if (!jumpscare.IsActive)
            {
                return;
            }

            if (_bowserJumpscareTexture != null)
            {
                spriteBatch.Draw(_bowserJumpscareTexture, viewport, Color.White);
            }
            else if (_enemyTexture != null)
            {
                // Missing asset fallback: stretch the regular Bowser frame over the
                // whole screen so the scare still works. Drop the dedicated PNG at
                // Content/Sprites/BowserJumpscare.png to replace this.
                spriteBatch.Draw(
                    _enemyTexture,
                    viewport,
                    BowserJumpscareFallbackSource,
                    Color.White);
            }

            float flash = Math.Max(0f, 1f - jumpscare.Progress * 3f);
            spriteBatch.Draw(_pixel, viewport, Color.Red * (0.22f * flash));
        }

        private static void DrawTitleScreen(SpriteBatch spriteBatch, SpriteFont font, Rectangle viewport)
        {
            const float titleScale = 4f;
            const float promptScale = 1.5f;
            const float titleOpacity = 0.82f;
            const string title = "TEAM UNO";
            const string startPrompt = "PRESS ENTER TO START";

            Vector2 titleSize = font.MeasureString(title) * titleScale;
            Vector2 titlePosition = new Vector2(
                viewport.Center.X - titleSize.X / 2f,
                viewport.Center.Y - 100f);
            spriteBatch.DrawString(
                font, title, titlePosition + new Vector2(4, 4), Color.Black * titleOpacity,
                0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(
                font, title, titlePosition, Color.White * titleOpacity,
                0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);

            Vector2 promptSize = font.MeasureString(startPrompt) * promptScale;
            Vector2 promptPosition = new Vector2(
                viewport.Center.X - promptSize.X / 2f,
                viewport.Center.Y + 100f);
            spriteBatch.DrawString(
                font, startPrompt, promptPosition, Color.White * titleOpacity,
                0f, Vector2.Zero, promptScale, SpriteEffects.None, 0f);
        }

        private void DrawEndScreen(
            SpriteBatch spriteBatch,
            SpriteFont font,
            Rectangle viewport,
            string title,
            string subtitle,
            string primaryAction,
            string secondaryAction)
        {
            const int panelWidth = 640;
            const int panelHeight = 250;
            Rectangle panel = new Rectangle(
                viewport.Center.X - panelWidth / 2,
                viewport.Center.Y - panelHeight / 2,
                panelWidth,
                panelHeight);
            spriteBatch.Draw(_pixel, panel, Color.Black * 0.88f);

            DrawCenteredText(spriteBatch, font, title, viewport.Center.X, panel.Y + 32, Color.White);
            DrawCenteredText(spriteBatch, font, subtitle, viewport.Center.X, panel.Y + 90, Color.White);
            DrawCenteredText(spriteBatch, font, primaryAction, viewport.Center.X, panel.Y + 150, Color.White);
            DrawCenteredText(spriteBatch, font, secondaryAction, viewport.Center.X, panel.Y + 190, Color.White);
        }

        private static void DrawCenteredText(
            SpriteBatch spriteBatch,
            SpriteFont font,
            string text,
            int centerX,
            int y,
            Color color)
        {
            Vector2 size = font.MeasureString(text);
            Vector2 position = new Vector2(centerX - size.X / 2f, y);
            spriteBatch.DrawString(font, text, position + new Vector2(2, 2), Color.Black);
            spriteBatch.DrawString(font, text, position, color);
        }

        private static void DrawText(SpriteBatch spriteBatch, SpriteFont font, string text, Vector2 position)
        {
            spriteBatch.DrawString(font, text, position + new Vector2(2, 2), Color.Black);
            spriteBatch.DrawString(font, text, position, Color.White);
        }

        private void DrawMenu(SpriteBatch spriteBatch, SpriteFont font, MenuScreen menu, Rectangle viewport)
        {
            if (menu.IsLevelSelection && menu.LevelColumnCount > 0)
            {
                DrawLevelMenu(spriteBatch, font, menu, viewport);
                return;
            }

            List<string> lines = menu.GetLines();
            float widest = Math.Max(
                font.MeasureString(menu.Title).X,
                font.MeasureString(menu.Instructions).X);
            foreach (string line in lines)
            {
                widest = Math.Max(widest, font.MeasureString("> " + line).X);
            }

            const int padding = 24;
            int rowHeight = font.LineSpacing + 6;
            int height = (lines.Count + 2) * rowHeight + padding * 2;
            Rectangle panel = new Rectangle(
                viewport.Center.X - (int)widest / 2 - padding,
                viewport.Center.Y - height / 2,
                (int)widest + padding * 2,
                height);

            spriteBatch.Draw(_pixel, viewport, Color.Black * 0.4f);
            spriteBatch.Draw(_pixel, panel, Color.Black * 0.85f);
            DrawCenteredText(spriteBatch, font, menu.Title, viewport.Center.X, panel.Y + padding, Color.White);

            int y = panel.Y + padding + rowHeight;
            for (int index = 0; index < lines.Count; index = index + 1)
            {
                string text = lines[index];
                Color color = Color.White;
                if (index == menu.SelectedIndex)
                {
                    text = "> " + text;
                    color = Color.Yellow;
                }

                spriteBatch.DrawString(font, text, new Vector2(panel.X + padding, y), color);
                y = y + rowHeight;
            }

            DrawCenteredText(
                spriteBatch, font, menu.Instructions, viewport.Center.X, y + 6, Color.LightGray);
        }

        private void DrawLevelMenu(SpriteBatch spriteBatch, SpriteFont font, MenuScreen menu, Rectangle viewport)
        {
            const int padding = 20;
            int columnCount = menu.LevelColumnCount;
            int availableWidth = viewport.Width - 48 - padding * 2;
            int columnWidth = Math.Max(72, availableWidth / columnCount);
            int panelWidth = columnWidth * columnCount + padding * 2;
            int rowHeight = font.LineSpacing + 6;
            int maximumRows = 0;
            for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
            {
                maximumRows = Math.Max(
                    maximumRows,
                    menu.GetLevelColumnIndices(columnIndex).Count);
            }

            int panelHeight = padding * 2 + rowHeight * (maximumRows + 4);
            Rectangle panel = new Rectangle(
                viewport.Center.X - panelWidth / 2,
                viewport.Center.Y - panelHeight / 2,
                panelWidth,
                panelHeight);

            spriteBatch.Draw(_pixel, viewport, Color.Black * 0.4f);
            spriteBatch.Draw(_pixel, panel, Color.Black * 0.85f);
            DrawCenteredText(spriteBatch, font, menu.Title, viewport.Center.X, panel.Y + padding, Color.White);

            int headerY = panel.Y + padding + rowHeight;
            int entriesY = headerY + rowHeight;
            for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
            {
                int columnX = panel.X + padding + columnIndex * columnWidth;
                DrawCenteredText(
                    spriteBatch,
                    font,
                    menu.GetLevelColumnTitle(columnIndex),
                    columnX + columnWidth / 2,
                    headerY,
                    Color.LightGray);

                IReadOnlyList<int> areaIndices = menu.GetLevelColumnIndices(columnIndex);
                for (int row = 0; row < areaIndices.Count; row++)
                {
                    int areaIndex = areaIndices[row];
                    string label = menu.GetLevelLabel(areaIndex);
                    Color color = areaIndex == menu.SelectedIndex ? Color.Yellow : Color.White;
                    if (areaIndex == menu.SelectedIndex)
                    {
                        label = "> " + label;
                    }

                    spriteBatch.DrawString(
                        font,
                        label,
                        new Vector2(columnX + 6, entriesY + row * rowHeight),
                        color);
                }
            }

            int backY = entriesY + maximumRows * rowHeight;
            string backLabel = menu.SelectedIndex == menu.GetLines().Count - 1 ? "> Back" : "Back";
            spriteBatch.DrawString(
                font,
                backLabel,
                new Vector2(panel.X + padding + (columnCount - 1) * columnWidth + 6, backY),
                menu.SelectedIndex == menu.GetLines().Count - 1 ? Color.Yellow : Color.White);
            DrawCenteredText(
                spriteBatch,
                font,
                menu.Instructions,
                viewport.Center.X,
                backY + rowHeight,
                Color.LightGray);
        }

        // clean up _pixel
        public void Dispose()
        {
            _pixel?.Dispose();
            _worldRenderTarget?.Dispose();
        }
    }
}
