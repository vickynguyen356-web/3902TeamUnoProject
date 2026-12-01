using System;
using Microsoft.Xna.Framework;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.World
{
    internal sealed class PipeTransition
    {
        private const float DurationSeconds = 0.8f;
        private const float HalfDurationSeconds = DurationSeconds / 2f;
        private float _elapsedSeconds;

        public string DestinationArea { get; }
        public string DestinationSpawn { get; }
        public Vector2? DestinationPosition { get; }
        public Vector2? DestinationCameraPosition { get; }
        public string ExitDirection { get; }
        public bool FreezeCamera { get; }
        public Color? DestinationBackgroundColor { get; }
        public bool? DestinationIsUnderwater { get; }
        public string DestinationMusicTrack { get; }

        public float Opacity
        {
            get
            {
                if (_elapsedSeconds <= HalfDurationSeconds)
                {
                    return _elapsedSeconds / HalfDurationSeconds;
                }

                return 1f - (_elapsedSeconds - HalfDurationSeconds) / HalfDurationSeconds;
            }
        }

        public bool IsComplete
        {
            get { return _elapsedSeconds >= DurationSeconds; }
        }

        public PipeTransition(IBlock pipe)
        {
            DestinationArea = pipe.DestinationArea;
            DestinationSpawn = pipe.DestinationSpawn;
            DestinationPosition = pipe.DestinationPosition;
            DestinationCameraPosition = pipe.DestinationCameraPosition;
            ExitDirection = pipe.ExitDirection;
            FreezeCamera = pipe.FreezeCamera;
            DestinationBackgroundColor = pipe.DestinationBackgroundColor;
            DestinationIsUnderwater = pipe.DestinationIsUnderwater;
            DestinationMusicTrack = pipe.DestinationMusicTrack;
        }

        public bool AdvanceToDestination(float elapsedSeconds)
        {
            bool wasBeforeMidpoint = _elapsedSeconds < HalfDurationSeconds;
            _elapsedSeconds = Math.Min(DurationSeconds, _elapsedSeconds + elapsedSeconds);
            return wasBeforeMidpoint && _elapsedSeconds >= HalfDurationSeconds;
        }
    }
}
