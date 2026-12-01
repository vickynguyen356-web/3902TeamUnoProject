using System;

namespace TeamUno.Mario.Entities.Enemies
{
    internal sealed class TimedProjectileAttack
    {
        private readonly float _releaseTime;
        private readonly float _duration;
        private readonly Action _releaseProjectile;
        private float _elapsedSeconds;
        private bool _hasReleased;

        public bool IsActive { get; private set; }

        public TimedProjectileAttack(float releaseTime, float duration, Action releaseProjectile)
        {
            _releaseTime = releaseTime;
            _duration = duration;
            _releaseProjectile = releaseProjectile;
        }

        public void Start()
        {
            _elapsedSeconds = 0f;
            _hasReleased = false;
            IsActive = true;
        }

        public void Cancel()
        {
            IsActive = false;
        }

        public bool Update(float elapsedSeconds)
        {
            if (!IsActive)
            {
                return false;
            }

            _elapsedSeconds += elapsedSeconds;
            if (!_hasReleased && _elapsedSeconds >= _releaseTime)
            {
                _releaseProjectile();
                _hasReleased = true;
            }

            if (_elapsedSeconds >= _duration)
            {
                IsActive = false;
                return true;
            }

            return false;
        }
    }
}
