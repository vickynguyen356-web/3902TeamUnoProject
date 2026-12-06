using System;

namespace TeamUno.Mario.World
{
    /// <summary>
    /// One-shot full-screen Bowser jumpscare. The first Bowser that spots Mario
    /// sprints at him, then requests this overlay for a few seconds.
    /// </summary>
    internal sealed class BowserJumpscare
    {
        public const float DurationSeconds = 3f;

        private float _remainingSeconds;
        private float _elapsedSeconds;

        public bool IsActive
        {
            get
            {
                return _remainingSeconds > 0f;
            }
        }

        public float Progress
        {
            get
            {
                return Math.Clamp(_elapsedSeconds / DurationSeconds, 0f, 1f);
            }
        }

        public float ElapsedSeconds
        {
            get
            {
                return _elapsedSeconds;
            }
        }

        public bool Trigger()
        {
            if (IsActive)
            {
                return false;
            }

            _remainingSeconds = DurationSeconds;
            _elapsedSeconds = 0f;
            return true;
        }

        public void Update(float elapsedSeconds)
        {
            if (!IsActive)
            {
                return;
            }

            _remainingSeconds = Math.Max(0f, _remainingSeconds - elapsedSeconds);
            _elapsedSeconds += elapsedSeconds;
        }

        public void Reset()
        {
            _remainingSeconds = 0f;
            _elapsedSeconds = 0f;
        }
    }
}
