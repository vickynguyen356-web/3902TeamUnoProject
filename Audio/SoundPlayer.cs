using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Audio
{
    internal static class SoundPlayer
    {
        private static readonly Dictionary<string, SoundEffect> _effects =
            new Dictionary<string, SoundEffect>();
        // (original sound, deep fry stage) -> replacement sound
        private static readonly Dictionary<(string, int), (string Sound, float Chance)> Overrides =
        new Dictionary<(string, int), (string Sound, float Chance)>
        {
            { ("Audio/SoundEffects/jump", 3), ("Audio/SoundEffects/jump_fry3", 0.25f) },
            { ("Audio/SoundEffects/fireball", 3), ("Audio/SoundEffects/fireball_fry3", 0.40f) },
            { ("Audio/SoundEffects/pipepowerdown", 3), ("Audio/SoundEffects/pipepowerdown_fry3", 0.35f)},
        };
        private static readonly Random _random = new Random();
        private static ContentManager _content;
        // max detune per stage (index = DeepFry.Stage), pitch range is -1 to 1
        private static readonly float[] MaxDetune = { 0f, 0.15f, 0.40f, 0.80f };
        private static readonly float[] VolumeByStage = { 1f, 1f, 1f, 1f };
        public static DeepFryTimer DeepFry { get; private set; }

        public static void Initialize(ContentManager content, DeepFryTimer deepFry = null)
        {
            _content = content;
            DeepFry = deepFry;
        }

        // Suppressing use of insecure randomness
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Security", "CA5394:Do not use insecure randomness",
        Justification = "Audio pitch variation, not security-sensitive")]
        public static void Play(string name)
        {
            if (_content == null)
            {
                return;
            }

            int stage;
            if (DeepFry != null)
            {
                stage = DeepFry.Stage;
            }
            else
            {
                stage = 0;
            }

            if (stage == 0) 
            { // original sound
                SoundEffect originalEffect = Load(name);
                if (originalEffect != null)
                {
                    originalEffect.Play();
                }
                return;
            }

            int i = Math.Min(stage, MaxDetune.Length - 1);

            bool hasOverride = Overrides.TryGetValue((name, stage), out var replacement);
            // 1. explicit replacement for this exact sound + stage
            if (hasOverride && _random.NextDouble() < replacement.Chance)
            {
                SoundEffect swap = Load(replacement.Sound);
                if (swap != null)
                {
                    swap.Play(1f, 0f, 0f); // no detune: the replacement is already the "joke"
                    return;
                }
            }

            // 2. convention-based fried version, else the clean one with detune
            SoundEffect effect = null;
            if (hasOverride)
            {
                // chance for replacement troll sound fails, play clean sound
                effect = Load(name);
            }
            else
            {
                // no override, try fried version first
                effect = Load($"{name}_fry{stage}");

                if (effect == null)
                {
                    // no fried version, play clean sound w/ detune
                    effect = Load(name);
                }
            }

            if (effect == null)
            {
                return;
            }

            float pitch = ((float)_random.NextDouble() * 2f - 1f) * MaxDetune[i];
            effect.Play(VolumeByStage[i], Math.Clamp(pitch, -1f, 1f), 0f);
        }

        private static SoundEffect Load(string name)
        {
            if (_effects.TryGetValue(name, out SoundEffect effect))
            {
                return effect;
            }

            try
            {
                effect = _content.Load<SoundEffect>(name);
            }
            catch (ContentLoadException)
            {
                return null;
            }

            _effects[name] = effect;
            return effect;
        }
    }
}