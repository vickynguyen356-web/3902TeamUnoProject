using System;

namespace TeamUno.Mario.World
{
    internal class DeepFryTimer
    {
        public const float StageOneStartSeconds = 60f;
        public const float StageTwoStartSeconds = 120f;
        public const float StageThreeStartSeconds = 180f;

        public float ElapsedSeconds { get; private set; }
        public int Stage { get; private set; }
        public event Action<int> StageChanged;

        public float Intensity
        {
            get
            {
                float duration = StageThreeStartSeconds - StageOneStartSeconds;
                return Math.Clamp((ElapsedSeconds - StageOneStartSeconds) / duration, 0f, 1f);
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
