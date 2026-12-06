using System;

namespace TeamUno.Mario.Audio
{
    internal static class AudioSettings
    {
        private static float _musicVolume = 0.5f;
        public static event Action MusicVolumeChanged;
        public static float MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = Math.Clamp(value, 0f, 1f);
                MusicVolumeChanged?.Invoke();
            }
        }
    }
}