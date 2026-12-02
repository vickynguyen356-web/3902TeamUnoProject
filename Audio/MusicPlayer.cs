using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Audio
{
    internal class MusicPlayer
    {
        private readonly Dictionary<string, Song> _songs = new Dictionary<string, Song>();
        private readonly Dictionary<string, SoundEffect> _effects = new Dictionary<string, SoundEffect>();
        private readonly ContentManager _content;
        private string _currentTrack;
        private SoundEffectInstance _interrupt;
        private enum FadeState { None, Out, In }
        private const float FadeOutSeconds = 0.4f;
        private const float FadeInSeconds = 0.6f;
        private FadeState _fade = FadeState.None;
        private float _fadeVolume = 1f;
        private string _baseTrack;
        public DeepFryTimer DeepFry { get; }

        public MusicPlayer(ContentManager content, DeepFryTimer deepFry)
        {
            ArgumentNullException.ThrowIfNull(deepFry);
            _content = content;
            DeepFry = deepFry;
            MediaPlayer.IsRepeating = true;
            ApplyVolume();
            DeepFry.StageChanged += OnStageChanged;
            AudioSettings.MusicVolumeChanged += ApplyVolume;
        }

        public void Play(string trackName, bool restart = false)
        {
            if (trackName == null)
            {
                Stop();
                return;
            }

            _fade = FadeState.None;
            _fadeVolume = 1f;
            ApplyVolume();

            PlayResolved(trackName, restart);
        }

        private void PlayResolved(string baseName, bool restart)
        {
            string resolved = ResolveTrack(baseName);

            if (!restart && resolved == _currentTrack
                && (MediaPlayer.State == MediaState.Playing || _interrupt != null))
            {
                return;
            }

            // fall back to the clean track if the fried one isn't made yet
            Song song = LoadSong(resolved) ?? LoadSong(baseName);
            if (song == null)
            {
                return;
            }

            MediaPlayer.Play(song);
            if (_interrupt != null)
            {
                MediaPlayer.Pause(); // star theme still playing, song waits
            }

            _baseTrack = baseName;
            _currentTrack = resolved;
        }

        public void Stop()
        {
            ClearInterrupt();
            MediaPlayer.Stop();
            _currentTrack = null;
            _baseTrack = null;
            _fade = FadeState.None;
            _fadeVolume = 1f;
            ApplyVolume();
        }

        public void Pause()
        {
            if (_interrupt != null)
            {
                _interrupt.Pause();
            }
            else
            {
                MediaPlayer.Pause();
            }
        }

        public void Resume()
        {
            if (_interrupt != null)
            {
                _interrupt.Resume();
            }
            else
            {
                MediaPlayer.Resume();
            }
        }

        public void PlayInterrupt(string name)
        {
            if (_interrupt != null)
            {
                return;
            }

            SoundEffect effect;
            if (!_effects.TryGetValue(name, out effect))
            {
                effect = _content.Load<SoundEffect>(name);
                _effects[name] = effect;
            }

            MediaPlayer.Pause();
            _interrupt = effect.CreateInstance();
            _interrupt.IsLooped = true;
            _interrupt.Play();
        }

        // stops the theme and resumes the level song where it left off
        public void StopInterrupt()
        {
            if (_interrupt == null)
            {
                return;
            }

            ClearInterrupt();
            MediaPlayer.Resume();
        }

        private void ClearInterrupt()
        {
            if (_interrupt != null)
            {
                _interrupt.Stop();
                _interrupt.Dispose();
                _interrupt = null;
            }
        }

        private void OnStageChanged(int stage)
        {
            if (_baseTrack == null)
            {
                return;
            }

            if (_interrupt != null)
            {
                // star theme is playing, swap silently
                PlayResolved(_baseTrack, restart: true);
                return;
            }

            _fade = FadeState.Out;
        }

        public void Update(float elapsedSeconds)
        {
            if (_fade == FadeState.None)
            {
                return;
            }

            if (_fade == FadeState.Out)
            {
                _fadeVolume -= elapsedSeconds / FadeOutSeconds;
                if (_fadeVolume <= 0f)
                {
                    _fadeVolume = 0f;
                    ApplyVolume();
                    if (_baseTrack != null)
                    {
                        PlayResolved(_baseTrack, restart: true); // swap while silent
                    }
                    _fade = FadeState.In;
                    return;
                }
            }
            else // FadeState.In
            {
                _fadeVolume += elapsedSeconds / FadeInSeconds;
                if (_fadeVolume >= 1f)
                {
                    _fadeVolume = 1f;
                    _fade = FadeState.None;
                }
            }

            ApplyVolume();
        }

        private string ResolveTrack(string baseName)
        {
            return DeepFry.Stage == 0 ? baseName : $"{baseName}_fry{DeepFry.Stage}";
        }

        private Song LoadSong(string name)
        {
            if (_songs.TryGetValue(name, out Song song))
            {
                return song;
            }

            try
            {
                song = _content.Load<Song>(name);
            }
            catch (ContentLoadException)
            {
                return null; // that version doesn't exist yet
            }

            _songs[name] = song;
            return song;
        }
        private void ApplyVolume()
        {
            MediaPlayer.Volume = AudioSettings.MusicVolume * _fadeVolume;
        }
    }
}