using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace TeamUno.Mario.Audio
{
    internal class InterruptPlayer
    {
        private readonly ContentCache<SoundEffect> _effects;
        private SoundEffectInstance _instance;

        public InterruptPlayer(ContentManager content)
        {
            _effects = new ContentCache<SoundEffect>(content);
        }

        public bool IsPlaying => _instance != null;

        // returns true if interrupt actually started
        public bool Start(string name)
        {
            if (_instance != null)
            {
                return false;
            }

            SoundEffect effect = _effects.TryGet(name);
            if (effect == null)
            {
                return false;
            }

            _instance = effect.CreateInstance();
            _instance.IsLooped = true;
            _instance.Play();
            return true;
        }

        public void Pause() => _instance?.Pause();
        public void Resume() => _instance?.Resume();

        public void Stop()
        {
            if (_instance == null)
            {
                return;
            }

            _instance.Stop();
            _instance.Dispose();
            _instance = null;
        }
    }
}