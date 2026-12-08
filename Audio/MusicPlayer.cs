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
        private readonly ContentCache<Song> _songs;
        private readonly InterruptPlayer _interrupt;
        private readonly VolumeFader _fader = new VolumeFader();
        private string _currentTrack;
        private string _baseTrack;
        public DeepFryTimer DeepFry { get; }

        public MusicPlayer(ContentManager content, DeepFryTimer deepFry)
        {
            ArgumentNullException.ThrowIfNull(deepFry);
            _songs = new ContentCache<Song>(content);
            _interrupt = new InterruptPlayer(content);
            DeepFry = deepFry;
            MediaPlayer.IsRepeating = true;
            ApplyVolume();
            DeepFry.StageChanged += OnStageChanged;
            AudioSettings.MusicVolumeChanged += ApplyVolume;
        }

        public void Play(string trackName, bool restart = false, bool loop = true)
        {
            if (trackName == null)
            {
                Stop();
                return;
            }

            _fader.Cancel();
            ApplyVolume();
            MediaPlayer.IsRepeating = loop;
            PlayResolved(trackName, restart);
        }

        private void PlayResolved(string baseName, bool restart)
        {
            string resolved = ResolveTrack(baseName);

            if (!restart && resolved == _currentTrack
                && (MediaPlayer.State == MediaState.Playing || _interrupt.IsPlaying))
            {
                return;
            }

            // fall back to the clean track if the fried one isn't made yet
            Song song = _songs.TryGet(resolved) ?? _songs.TryGet(baseName);
            if (song == null)
            {
                return;
            }

            MediaPlayer.Play(song);
            if (_interrupt.IsPlaying)
            {
                MediaPlayer.Pause(); // star theme still playing, song waits
            }

            _baseTrack = baseName;
            _currentTrack = resolved;
        }

        public void Stop()
        {
            _interrupt.Stop();
            MediaPlayer.Stop();
            _currentTrack = null;
            _baseTrack = null;
            _fader.Cancel();
            ApplyVolume();
        }

        public void Pause()
        {
            if (_interrupt.IsPlaying)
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
            if (_interrupt.IsPlaying)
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
            if (_interrupt.Start(name))
            {
                MediaPlayer.Pause();
            }
        }

        // stops the theme and resumes the level song where it left off
        public void StopInterrupt()
        {
            if (!_interrupt.IsPlaying)
            {
                return;
            }

            _interrupt.Stop();
            MediaPlayer.Resume();
        }

        private void OnStageChanged(int stage)
        {
            if (_baseTrack == null)
            {
                return;
            }

            if (_interrupt.IsPlaying)
            {
                // star theme is playing, swap silently
                PlayResolved(_baseTrack, restart: true);
                return;
            }

            _fader.StartFadeOut();
        }

        public void Update(float elapsedSeconds)
        {
            if (!_fader.IsActive)
            {
                return;
            }

            bool silent = _fader.Update(elapsedSeconds);
            ApplyVolume();
            if (silent && _baseTrack != null)
            {
                PlayResolved(_baseTrack, restart: true); // swap while silent
            }
        }

        private string ResolveTrack(string baseName)
        {
            return DeepFry.Stage == 0 ? baseName : $"{baseName}_fry{DeepFry.Stage}";
        }
        private void ApplyVolume()
        {
            MediaPlayer.Volume = AudioSettings.MusicVolume * _fader.Volume;
        }
    }
}