using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Audio;
using TeamUno.Mario.Entities.Blocks;
using TeamUno.Mario.Entities.Enemies;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Entities.Projectiles;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal class Level
    {
        private LevelDefinition _definition;
        private TrollLevelBehavior _trollBehavior;
        private ShellGate _shellGate;
        // lists for the blocks, items, enemies, and projectiles in the level
        private readonly List<IBlock> _blocks = new List<IBlock>();
        private readonly List<IItem> _items = new List<IItem>();
        private readonly List<IEnemy> _enemies = new List<IEnemy>();
        private readonly List<IProjectile> _projectiles = new List<IProjectile>();
        private readonly List<PulleyPlatformPair> _pulleyPlatforms = new List<PulleyPlatformPair>();
        private readonly List<Rectangle> _pulleyRopes = new List<Rectangle>();
        private readonly BowserJumpscare _jumpscare = new BowserJumpscare();
        // read only lists
        private readonly IReadOnlyList<IBlock> _readOnlyBlocks;
        private readonly IReadOnlyList<IItem> _readOnlyItems;
        private readonly IReadOnlyList<IEnemy> _readOnlyEnemies;
        private readonly IReadOnlyList<IProjectile> _readOnlyProjectiles;
        private readonly IReadOnlyList<Rectangle> _readOnlyPulleyRopes;
        public BowserJumpscare Jumpscare
        {
            get
            {
                return _jumpscare;
            }
        }

        public bool HasBowser { get; private set; }
        public bool IsBowserDefeated { get; private set; }

        public IReadOnlyList<Rectangle> PulleyRopes
        {
            get
            {
                return _readOnlyPulleyRopes;
            }
        }

        public LevelDefinition Definition
        {
            get
            {
                return _definition;
            }
        }

        public IReadOnlyList<IBlock> Blocks
        {
            get
            {
                return _readOnlyBlocks;
            }
        }

        public IReadOnlyList<IItem> Items
        {
            get
            {
                return _readOnlyItems;
            }
        }

        public IReadOnlyList<IEnemy> Enemies
        {
            get
            {
                return _readOnlyEnemies;
            }
        }

        public IReadOnlyList<IProjectile> Projectiles
        {
            get
            {
                return _readOnlyProjectiles;
            }
        }

        public Level(LevelDefinition definition)
        {
            ArgumentNullException.ThrowIfNull(definition);

            _definition = definition;
            _readOnlyBlocks = _blocks.AsReadOnly();
            _readOnlyItems = _items.AsReadOnly();
            _readOnlyEnemies = _enemies.AsReadOnly();
            _readOnlyProjectiles = _projectiles.AsReadOnly();
            _readOnlyPulleyRopes = _pulleyRopes.AsReadOnly();
            LoadDefinition();
        }

        public void Update(GameTime gameTime, LevelUpdateContext context)
        {
            LevelItemManager.Update(gameTime, Definition, _items, context.PlayerBounds);
            UpdateEnemies(gameTime, context);
            UpdateBlocks(gameTime);
            UpdatePulleyPlatforms(gameTime);
            UpdateProjectiles(gameTime);
        }

        private void UpdateEnemies(GameTime gameTime, LevelUpdateContext context)
        {
            LevelEnemyManager.Update(
                gameTime,
                Definition,
                context,
                _readOnlyBlocks,
                _enemies,
                _items,
                _projectiles,
                AddEnemy);

            foreach (IEnemy enemy in _enemies)
            {
                if (enemy is Bowser bowser && bowser.ConsumeJumpscareRequest())
                {
                    if (_jumpscare.Trigger())
                    {
                        SoundPlayer.Play("Audio/SoundEffects/bowserfall");
                    }

                    break;
                }
            }

            if (!HasBowser)
            {
                return;
            }

            IsBowserDefeated = true;
            foreach (IEnemy enemy in _enemies)
            {
                if (enemy is Bowser bowser && bowser.IsLevelBoss && !bowser.IsDead)
                {
                    IsBowserDefeated = false;
                    break;
                }
            }
        }

        private void UpdateBlocks(GameTime gameTime)
        {
            for (int index = _blocks.Count - 1; index >= 0; index = index - 1)
            {
                IBlock block = _blocks[index];
                if (block.IsRemovalReady)
                {
                    _blocks.RemoveAt(index);
                }
                else
                {
                    block.Update(gameTime);
                }
            }
        }

        private void UpdatePulleyPlatforms(GameTime gameTime)
        {
            PulleyPlatformSystem.Update(
                gameTime,
                _pulleyPlatforms,
                _pulleyRopes);
        }

        private void UpdateProjectiles(GameTime gameTime)
        {
            LevelProjectileManager.Update(
                gameTime,
                Definition,
                _projectiles,
                _readOnlyBlocks,
                AddEnemy);
        }

        public void ApplyTrollMovement(MarioPlayer player, float elapsedSeconds, bool deepFryActive)
        {
            _trollBehavior.ApplyMovement(player, elapsedSeconds, deepFryActive);
        }

        public void UpdateTrollObjects(MarioPlayer player, float elapsedSeconds)
        {
            _trollBehavior.UpdateObjects(player, elapsedSeconds);
            _shellGate.Update(player);
        }

        public void UpdateJumpscare(float elapsedSeconds)
        {
            _jumpscare.Update(elapsedSeconds);
        }

        public void AddEnemy(IEnemy enemy)
        {
            ArgumentNullException.ThrowIfNull(enemy);
            if (enemy is Enemy enemyInstance)
            {
                enemyInstance.SetWorldBlocks(_readOnlyBlocks);
            }
            if (enemy is Lakitu lakitu)
            {
                lakitu.ThrowRequested += SpawnLakituDrop;
            }
            if (enemy is CoinThiefKoopa thief)
            {
                thief.CoinDropped += _items.Add;
            }
            _enemies.Add(enemy);
            if (enemy is Bowser bowser && bowser.IsLevelBoss)
            {
                bowser.AbsorbsFireballs = Definition.Trolls.Enabled && HasCastleAxe();
                HasBowser = true;
                IsBowserDefeated = false;
            }
        }

        private void SpawnLakituDrop(Lakitu lakitu, float direction)
        {
            LakituDrops.Spawn(lakitu, direction, AddEnemy, _items.Add);
        }

        private bool HasCastleAxe()
        {
            foreach (IBlock block in _blocks)
            {
                if (block.Type == BlockType.Axe && !block.IsDeleted)
                {
                    return true;
                }
            }
            return false;
        }

        public void AddProjectile(IProjectile projectile)
        {
            ArgumentNullException.ThrowIfNull(projectile);

            _projectiles.Add(projectile);
        }

        public void CollectProjectiles(IProjectileEmitter emitter)
        {
            foreach (IProjectile projectile in emitter.Projectiles)
            {
                AddProjectile(projectile);
            }

            emitter.ClearProjectiles();
        }

        internal void RemoveDeletedBlocks()
        {
            for (int index = _blocks.Count - 1; index >= 0; index = index - 1)
            {
                if (_blocks[index].IsRemovalReady)
                {
                    _blocks.RemoveAt(index);
                }
            }
        }

        internal bool IsLavaAt(Rectangle bounds)
        {
            return LevelEnvironment.IsLavaAt(
                bounds,
                Definition);
        }

        internal bool TryActivateCastleAxe(Rectangle playerBounds)
        {
            bool defeated = LevelBlockBehavior.TryActivateCastleAxe(
                HasBowser,
                IsBowserDefeated,
                playerBounds,
                _readOnlyBlocks,
                _readOnlyEnemies);
            IsBowserDefeated = defeated || IsBowserDefeated;
            return defeated;
        }

        public void Reset()
        {
            LoadDefinition();
        }

        public void LoadArea(LevelDefinition definition)
        {
            ArgumentNullException.ThrowIfNull(definition);
            _definition = definition;
            LoadDefinition();
        }

        public int CollectBlockItems()
        {
            return LevelBlockBehavior.CollectItems(
                Definition,
                _blocks,
                _items);
        }

        internal VineSpawnDefinition GetVineTravelRequest()
        {
            return LevelBlockBehavior.GetVineTravelRequest(_readOnlyBlocks);
        }

        internal void CarryPlayerWithMovingPlatforms(
            MarioPlayer player,
            Rectangle previousPlayerBounds)
        {
            LevelBlockBehavior.CarryPlayerWithMovingPlatforms(
                _readOnlyBlocks,
                player,
                previousPlayerBounds);
        }

        internal void BeginFlagpoleSequence()
        {
            LevelBlockBehavior.BeginFlagpoleSequence(_readOnlyBlocks);
        }

        internal void UpdateFlagpoleFlags(GameTime gameTime)
        {
            LevelBlockBehavior.UpdateFlagpoleFlags(_readOnlyBlocks, gameTime);
        }

        internal bool ResolveLevelFinishWalk(MarioPlayer player, Rectangle previousBounds)
        {
            return LevelBlockBehavior.ResolveLevelFinishWalk(
                Definition,
                _readOnlyBlocks,
                player,
                previousBounds);
        }

        public IBlock GetPipeTravelRequest()
        {
            return LevelBlockBehavior.GetPipeTravelRequest(_blocks);
        }

        private void LoadDefinition()
        {
            HasBowser = false;
            IsBowserDefeated = false;
            _jumpscare.Reset();
            LevelLoader.Load(
                Definition,
                _blocks,
                _items,
                _enemies,
                _projectiles,
                _pulleyPlatforms,
                _pulleyRopes,
                AddEnemy);
            _trollBehavior = new TrollLevelBehavior(this);
            _shellGate = new ShellGate(this);
        }

        internal void ClearEnemies()
        {
            _enemies.Clear();

            // remove any enemy projectiles
            _projectiles.RemoveAll(projectile => projectile.IsEnemyProjectile ||
            projectile is KoopaShell);
        }
    }
}
