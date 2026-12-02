namespace TeamUno.Mario.Audio
{
    internal class VolumeFader
    {
        private enum FadeState { None, Out, In }
        private const float FadeOutSeconds = 0.4f;
        private const float FadeInSeconds = 0.6f;
        private FadeState _state = FadeState.None;
        public float Volume { get; private set; } = 1f;
        public bool IsActive => _state != FadeState.None;

        public void StartFadeOut()
        {
            _state = FadeState.Out;
        }

        public void Cancel()
        {
            _state = FadeState.None;
            Volume = 1f;
        }

        // returns true on frame the fade-out reaches silence (time to swap tracks)
        public bool Update(float elapsedSeconds)
        {
            if (_state == FadeState.Out)
            {
                Volume -= elapsedSeconds / FadeOutSeconds;
                if (Volume <= 0f)
                {
                    Volume = 0f;
                    _state = FadeState.In;
                    return true;
                }
            }
            else if (_state == FadeState.In)
            {
                Volume += elapsedSeconds / FadeInSeconds;
                if (Volume >= 1f)
                {
                    Volume = 1f;
                    _state = FadeState.None;
                }
            }
            return false;
        }
    }
}