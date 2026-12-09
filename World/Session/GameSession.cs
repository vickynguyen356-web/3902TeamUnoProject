using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using TeamUno.Mario.Audio;
using TeamUno.Mario.Collision;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal class GameSession : IGameActions
    {
        private const float DeathDelaySeconds = 4f;
        private const float DeathAnimationDelaySeconds = 1f;
        private const float LevelTimerDurationSeconds = 300f;
        private const string StarTheme = "Audio/SoundEffects/invincibilityTheme";
        private readonly CollisionSystem _collisionSystem;
        private readonly MarioPlayer _player;
        private readonly Level _level;
        private readonly Camera _camera;
        private readonly IReadOnlyDictionary<string, LevelDefinition> _areas;
        private readonly string _startingAreaId;
        private readonly MusicPlayer _music;
        private readonly LevelFinishSequence _levelFinish = new LevelFinishSequence();
        private PipeTransition _pipeTransition;
        private float _deathTimeRemaining;
        private float _deathAnimationDelayRemaining;
        private bool _shouldExit;
        private bool _isStarThemePlaying;
        private bool _isMuted;
        private Color _backgroundColor;
        private bool _isUnderwater;
        private float _timeRemaining = LevelTimerDurationSeconds;
        private float _levelElapsedSeconds;

        public float RunElapsedSeconds
        {
            get
            {
                return DeepFry.ElapsedSeconds;
            }
        }

        public float LevelElapsedSeconds
        {
            get
            {
                return _levelElapsedSeconds;
            }
        }

        public DeepFryTimer DeepFry { get; }

        public int DeepFryStage
        {
            get
            {
                return DeepFry.Stage;
            }
        }

        public GameProgress Progress { get; } = new GameProgress();
        public GameSessionState State { get; private set; } = GameSessionState.Title;
        public float PipeTransitionOpacity
        {
            get { return _pipeTransition?.Opacity ?? 0f; }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
        }

        public bool IsUnderwater
        {
            get { return _isUnderwater; }
        }

        public int TimeRemaining
        {
            get { return (int)Math.Ceiling(_timeRemaining); }
        }

        public MarioPlayer Player
        {
            get
            {
                return _player;
            }
        }

        public Level Level
        {
            get
            {
                return _level;
            }
        }

        public Camera Camera
        {
            get
            {
                return _camera;
            }
        }

        public bool CanControlPlayer
        {
            get
            {
                return State == GameSessionState.Playing;
            }
        }

        public bool ShouldExit
        {
            get
            {
                return _shouldExit;
            }
            private set
            {
                _shouldExit = value;
            }
        }

        public GameSession(
            MarioPlayer player,
            Level level,
            Camera camera,
            IReadOnlyDictionary<string, LevelDefinition> areas,
            MusicPlayer music,
            DeepFryTimer deepFry)
        {
            ArgumentNullException.ThrowIfNull(player);
            ArgumentNullException.ThrowIfNull(level);
            ArgumentNullException.ThrowIfNull(camera);
            ArgumentNullException.ThrowIfNull(areas);
            ArgumentNullException.ThrowIfNull(music);
            ArgumentNullException.ThrowIfNull(deepFry);

            _player = player;
            _level = level;
            _camera = camera;
            _areas = areas;
            _backgroundColor = level.Definition.BackgroundColor;
            _isUnderwater = level.Definition.IsUnderwater;
            _startingAreaId = level.Definition.LevelStartAreaId;
            _collisionSystem = CollisionSystem.CreateDefault(Progress);
            _music = music;
            DeepFry = deepFry;
            Camera.Follow(Player.Bounds);
        }

        public void Update(GameTime gameTime, bool isJumpHeld = false)
        {
            float elapsedSeconds = CalculateElapsedSeconds(gameTime);

            switch (State)
            {
                case GameSessionState.Playing:
                    UpdateGameplay(gameTime, elapsedSeconds, isJumpHeld);
                    break;
                case GameSessionState.Dying:
                    UpdateDeath(gameTime, elapsedSeconds);
                    break;
                case GameSessionState.FinishingLevel:
                    UpdateLevelFinish(gameTime, elapsedSeconds);
                    break;
                case GameSessionState.PipeTransition:
                    UpdatePipeTransition(elapsedSeconds);
                    break;
            }
        }

        private void UpdateStarMusic()
        {
            bool starActive = Player.IsStarActive && !Player.IsDead;

            if (starActive && !_isStarThemePlaying)
            {
                _music.PlayInterrupt(StarTheme);
                _isStarThemePlaying = true;
            }
            else if (!starActive && _isStarThemePlaying)
            {
                _music.StopInterrupt();
                _isStarThemePlaying = false;
            }
        }

        private void UpdateGameplay(GameTime gameTime, float elapsedSeconds, bool isJumpHeld)
        {
            Level.UpdateJumpscare(elapsedSeconds);
            if (Level.Jumpscare.IsActive)
            {
                // Freeze the action behind the full-screen Bowser scare.
                Player.UpdateAnimation(gameTime);
                return;
            }

            DeepFry.Update(elapsedSeconds);
            _music.Update(elapsedSeconds);

            _levelElapsedSeconds += elapsedSeconds;
            _timeRemaining = Math.Max(0f, _timeRemaining - elapsedSeconds);
            if (_timeRemaining <= 0f)
            {
                Player.DieFromFall();
            }

            if (Player.IsDead)
            {
                BeginDeath();
                Player.UpdateAnimation(gameTime);
                return;
            }

            Level.ApplyTrollMovement(Player, elapsedSeconds, DeepFryStage > 0);
            Rectangle previousPlayerBounds = Player.Bounds;
            Player.UpdateState(elapsedSeconds);
            if (previousPlayerBounds.Height != Player.Bounds.Height)
            {
                // A form resize preserves Mario's feet; it is not movement to sweep through collisions.
                previousPlayerBounds = Player.Bounds;
            }

            Player.UpdateVelocity(elapsedSeconds, isJumpHeld);
            Player.UpdatePosition(elapsedSeconds);
            if (Level.IsLavaAt(Player.Bounds))
            {
                Player.DieFromFall();
            }

            if (Player.IsDead)
            {
                BeginDeath();
                Player.UpdateAnimation(gameTime);
                return;
            }

            bool bowserWasDefeated = Level.IsBowserDefeated;
            if (Level.TryActivateCastleAxe(Player.Bounds))
            {
                Progress.AddScore(5000);
            }

            Level.CollectProjectiles(Player);
            UpdateStarMusic();
            LevelUpdateContext context = new LevelUpdateContext(
                Player.Bounds, Player.FacingDirection, _levelElapsedSeconds);
            Level.Update(gameTime, context);
            Level.UpdateTrollObjects(Player, elapsedSeconds);
            bool bowserDefeatedThisFrame = !bowserWasDefeated && Level.IsBowserDefeated;
            Level.CarryPlayerWithMovingPlatforms(Player, previousPlayerBounds);
            _collisionSystem.Update(this, previousPlayerBounds, isJumpHeld);
            Level.CollectProjectiles(Player);

            int coinsCollected = Level.CollectBlockItems();
            for (int index = 0; index < coinsCollected; index = index + 1)
            {
                Progress.AddCoin();
            }

            VineSpawnDefinition climbedVine = Level.GetVineTravelRequest();
            if (climbedVine != null)
            {
                if (climbedVine.DestinationArea != null)
                {
                    LevelDefinition destination = _areas[climbedVine.DestinationArea];
                    if (!string.Equals(Level.Definition.LevelStartAreaId,
                        destination.LevelStartAreaId, StringComparison.OrdinalIgnoreCase))
                    {
                        _timeRemaining = LevelTimerDurationSeconds;
                    }
                    LoadArea(climbedVine.DestinationArea, climbedVine.DestinationSpawn);
                    return;
                }

                Vector2 exitPosition = new Vector2(
                    climbedVine.DestinationPosition.X + 48f,
                    climbedVine.DestinationPosition.Y - Player.Bounds.Height);
                Player.CompleteVineClimb(exitPosition);
                _backgroundColor = climbedVine.BackgroundColor;
                _isUnderwater = climbedVine.LevelType.Contains(
                    "UNDERWATER", StringComparison.OrdinalIgnoreCase);
                _music.Play(climbedVine.MusicTrack);
                Camera.SetMaximumX(climbedVine.CameraMaxX);
                Camera.MoveTo(climbedVine.CameraPosition.X, climbedVine.CameraPosition.Y);
            }

            Level.RemoveDeletedBlocks();
            IBlock pipe = Level.GetPipeTravelRequest();
            if (Player.Bounds.Top >= Level.Definition.Height
                || (Player.IsGravityReversed && Player.Bounds.Bottom <= 0))
            {
                Player.DieFromFall();
            }

            Rectangle? touchedFlagpole = Player.TouchedFlagpole;
            Player.StopFlagpoleSlide();

            if (Player.IsDead)
            {
                BeginDeath();
            }
            else if (bowserDefeatedThisFrame)
            {
                BeginBowserRescue();
            }
            else if (touchedFlagpole.HasValue
                && !Level.Definition.Trolls.FlagSuction
                && !Player.IsChangingForm
                && (!Level.HasBowser || Level.IsBowserDefeated))
            {
                BeginFlagpoleFinish(touchedFlagpole.Value);
            }
            else if (pipe != null && !Player.IsChangingForm)
            {
                BeginPipeTransition(pipe);
                return;
            }

            Player.UpdateAnimation(gameTime);
            Camera.Follow(Player.Bounds);
            Player.ClearPipeEntryRequest();
        }

        private void BeginPipeTransition(IBlock pipe)
        {
            _pipeTransition = new PipeTransition(pipe);
            Player.SetMovementEffects(1f, false);
            Player.ClearControls();
            State = GameSessionState.PipeTransition;
            SoundPlayer.Play("Audio/SoundEffects/pipepowerdown");
        }

        private void UpdatePipeTransition(float elapsedSeconds)
        {
            if (_pipeTransition.AdvanceToDestination(elapsedSeconds))
            {
                LoadPipeDestination(_pipeTransition);
                State = GameSessionState.PipeTransition;
            }

            if (_pipeTransition.IsComplete)
            {
                _pipeTransition = null;
                State = GameSessionState.Playing;
            }
        }

        private void LoadPipeDestination(PipeTransition transition)
        {
            if (string.Equals(
                transition.DestinationArea, Level.Definition.Id, StringComparison.OrdinalIgnoreCase)
                && transition.DestinationPosition.HasValue)
            {
                ApplyAreaEnvironment(
                    Level.Definition,
                    transition.DestinationBackgroundColor,
                    transition.DestinationIsUnderwater);
                _music.Play(transition.DestinationMusicTrack ?? Level.Definition.MusicTrack);
                Player.EnterPipe(transition.DestinationPosition.Value, _isUnderwater, transition.ExitDirection);
                MoveCamera(transition.DestinationCameraPosition ?? Vector2.Zero, transition.FreezeCamera);
            }
            else
            {
                LoadArea(
                    transition.DestinationArea,
                    transition.DestinationSpawn,
                    transition.DestinationPosition,
                    transition.DestinationCameraPosition,
                    transition.FreezeCamera,
                    transition.ExitDirection,
                    transition.DestinationBackgroundColor,
                    transition.DestinationIsUnderwater,
                    transition.DestinationMusicTrack);
            }
        }

        private void BeginDeath()
        {
            _music.Stop();
            _isStarThemePlaying = false;
            SoundPlayer.Play("Audio/SoundEffects/death");
            Progress.LoseLife();
            State = GameSessionState.Dying;
            _deathTimeRemaining = DeathDelaySeconds;
            _deathAnimationDelayRemaining = DeathAnimationDelaySeconds;
            Player.ClearControls();
            Player.BeginDeathAnimation();
        }

        private void BeginBowserRescue()
        {
            _music.Stop();
            _isStarThemePlaying = false;
            State = GameSessionState.FinishingLevel;
            _levelFinish.BeginAfterBoss();
            Player.ClearControls();
            Level.ClearEnemies();
        }

        private void UpdateDeath(GameTime gameTime, float elapsedSeconds)
        {
            float animationElapsedSeconds = elapsedSeconds;
            if (_deathAnimationDelayRemaining > 0f)
            {
                float delayElapsedSeconds = Math.Min(
                    _deathAnimationDelayRemaining,
                    animationElapsedSeconds);
                _deathAnimationDelayRemaining -= delayElapsedSeconds;
                animationElapsedSeconds -= delayElapsedSeconds;
            }

            Player.UpdateDeathAnimation(animationElapsedSeconds);
            Player.UpdateAnimation(gameTime);
            _deathTimeRemaining = _deathTimeRemaining - elapsedSeconds;
            if (_deathTimeRemaining > 0)
            {
                return;
            }

            if (!Progress.InfiniteLives && Progress.Lives == 0)
            {
                State = GameSessionState.GameOver;
                SoundPlayer.Play("Audio/SoundEffects/gameover");
                return;
            }

            _timeRemaining = LevelTimerDurationSeconds;
            _levelElapsedSeconds = 0f;
            Player.Respawn();
            LoadArea(Level.Definition.LevelStartAreaId);
        }

        private void BeginFlagpoleFinish(Rectangle flagpoleBounds)
        {
            _music.Stop();
            _isStarThemePlaying = false;
            SoundPlayer.Play("Audio/SoundEffects/flagpole");
            State = GameSessionState.FinishingLevel;
            Player.SetMovementEffects(1f, false);
            _levelFinish.BeginFlagSlide(Player, flagpoleBounds);
            Level.BeginFlagpoleSequence();
            Player.ClearControls();
            Level.ClearEnemies();
        }

        private void UpdateLevelFinish(GameTime gameTime, float elapsedSeconds)
        {
            if (_levelFinish.Update(Player, Level, gameTime, elapsedSeconds))
            {
                string nextAreaId = Level.Definition.NextAreaId;
                if (nextAreaId == null)
                {
                    if (Level.Definition.Trolls.Enabled && DeepFryStage == 0)
                    {
                        LoadArea(_startingAreaId);
                    }
                    else
                    {
                        State = GameSessionState.Won;
                        _music.Play("Audio/Tracks/levelComplete", loop: false);
                    }
                }
                else
                {
                    LoadArea(nextAreaId);
                }
            }

            Player.UpdateAnimation(gameTime);
            Camera.Follow(Player.Bounds);
        }

        public void TogglePause()
        {
            if (State == GameSessionState.Playing)
            {
                OpenMenu();
                SoundPlayer.Play("Audio/SoundEffects/pause");
                _music.Pause();
            }
            else if (State == GameSessionState.Menu)
            {
                CloseMenu();
            }
        }

        public void StartGame()
        {
            if (State != GameSessionState.Title)
            {
                return;
            }

            DeepFry.Reset();

            Reset(_startingAreaId);
        }

        public void ReturnToTitle()
        {
            _music.Stop();
            _isStarThemePlaying = false;
            Player.ClearControls();
            State = GameSessionState.Title;
        }

        public void ToggleMute()
        {
            _isMuted = !_isMuted;
            if (_isMuted)
            {
                MediaPlayer.IsMuted = true;
                SoundEffect.MasterVolume = 0f;
            }
            else
            {
                MediaPlayer.IsMuted = false;
                SoundEffect.MasterVolume = 1f;
            }
        }

        public void Quit()
        {
            ShouldExit = true;
            _music.Stop();
        }

        public void Reset()
        {
            string areaId = Level.Definition.Id;
            if (State == GameSessionState.GameOver || State == GameSessionState.Won)
            {
                DeepFry.Reset();
                areaId = _startingAreaId;
            }
            Reset(areaId);
        }

        private void Reset(string areaId)
        {
            _music.Stop();
            _isStarThemePlaying = false;
            ShouldExit = false;
            Progress.Reset();
            _timeRemaining = LevelTimerDurationSeconds;
            _levelElapsedSeconds = 0f;
            if (State == GameSessionState.GameOver || State == GameSessionState.Won)
            {
                Player.Respawn();
            }
            else
            {
                Player.Reset();
            }
            LoadArea(areaId);
        }

        public void LoadArea(string areaId, string spawnId = "start")
        {
            LoadArea(areaId, spawnId, null);
        }

        private void LoadArea(
            string areaId,
            string spawnId,
            Vector2? spawnPosition,
            Vector2? cameraPosition = null,
            bool freezeCamera = false,
            string exitDirection = null,
            Color? backgroundColor = null,
            bool? isUnderwater = null,
            string musicTrack = null)
        {
            LevelDefinition definition = _areas[areaId];
            Vector2 spawn = spawnPosition ?? definition.GetSpawnPoint(spawnId);
            if (!Progress.InfiniteLives && Progress.Lives == 0)
            {
                Progress.Reset();
            }

            if (Player.IsDead)
            {
                _levelElapsedSeconds = 0f;
                Player.Respawn();
            }

            if (!string.Equals(
                Level.Definition.LevelStartAreaId,
                definition.LevelStartAreaId,
                StringComparison.OrdinalIgnoreCase))
            {
                _levelElapsedSeconds = 0f;
            }

            Level.LoadArea(definition);
            ApplyAreaEnvironment(definition, backgroundColor, isUnderwater);
            if (spawnPosition.HasValue)
            {
                Player.EnterPipe(spawnPosition.Value, _isUnderwater, exitDirection);
            }
            else
            {
                Player.EnterArea(spawn, _isUnderwater);
            }

            _music.Play(musicTrack ?? definition.MusicTrack);
            _deathTimeRemaining = 0;
            State = GameSessionState.Playing;
            Camera.SetLevelSize(definition.Width, definition.Height);
            MoveCamera(cameraPosition ?? definition.CameraStart, freezeCamera);
        }

        private void ApplyAreaEnvironment(LevelDefinition definition, Color? backgroundColor, bool? isUnderwater)
        {
            _backgroundColor = backgroundColor ?? definition.BackgroundColor;
            _isUnderwater = isUnderwater ?? definition.IsUnderwater;
        }

        private void MoveCamera(Vector2 cameraPosition, bool freezeCamera)
        {
            Camera.MoveTo(cameraPosition.X, cameraPosition.Y);
            if (freezeCamera)
            {
                Camera.PauseFollowing();
            }
            else
            {
                Camera.ResumeFollowing();
                Camera.Follow(Player.Bounds);
            }
        }

        private static float CalculateElapsedSeconds(GameTime gameTime)
        {
            const float maximumElapsedSeconds = 1f / 30f;
            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            return Math.Min(elapsedSeconds, maximumElapsedSeconds);
        }

        public IEnumerable<string> AreaIds
        {
            get
            {
                return _areas.Keys;
            }
        }

        public void OpenMenu()
        {
            if (State != GameSessionState.Playing)
            {
                return;
            }

            State = GameSessionState.Menu;
            Player.ClearControls();
            Player.SetSprinting(false);
            _music.Pause();
        }

        public void CloseMenu()
        {
            if (State == GameSessionState.Menu)
            {
                State = GameSessionState.Playing;
                _music.Resume();
            }
        }
    }
}
