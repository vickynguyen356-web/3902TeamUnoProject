using System;

namespace TeamUno.Mario.World
{
    internal class DeepFryTimer
    {
        public const float StageOneStartSeconds = 90f;
        public const float StageTwoStartSeconds = 180f;
        public const float StageThreeStartSeconds = 360f;

        private static float _effectsStartDelaySeconds = StageOneStartSeconds;

        public static float EffectsStartDelaySeconds
        {
            get
            {
                return _effectsStartDelaySeconds;
            }
            set
            {
                if (!float.IsFinite(value) || value < 0f)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _effectsStartDelaySeconds = value;
            }
        }

        public float ElapsedSeconds { get; private set; }
        public int Stage { get; private set; }
        public event Action<int> StageChanged;

        public float Intensity
        {
            get
            {
                float duration = Math.Max(1f, StageThreeStartSeconds - EffectsStartDelaySeconds);
                return Math.Clamp(
                    (ElapsedSeconds - EffectsStartDelaySeconds) / duration,
                    0f,
                    1f);
            }
        }

        internal void Update(float elapsedSeconds)
        {
            ElapsedSeconds += elapsedSeconds;
            int nextStage = 0;
            if (ElapsedSeconds >= StageThreeStartSeconds)
            {
                nextStage = 3;
            }
            else if (ElapsedSeconds >= StageTwoStartSeconds)
            {
                nextStage = 2;
            }
            else if (ElapsedSeconds >= StageOneStartSeconds)
            {
                nextStage = 1;
            }
            SetStage(nextStage);
        }

        internal void Reset()
        {
            ElapsedSeconds = 0f;
            SetStage(0);
        }

        private void SetStage(int stage)
        {
            if (Stage == stage)
            {
                return;
            }
            Stage = stage;
            StageChanged?.Invoke(stage);
        }
    }
}
