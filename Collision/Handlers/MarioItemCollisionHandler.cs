using TeamUno.Mario.Audio;
using TeamUno.Mario.Entities.Items;
using TeamUno.Mario.Entities.Player;
using TeamUno.Mario.Interfaces;
using TeamUno.Mario.World;

namespace TeamUno.Mario.Collision.Handlers
{
    internal class MarioItemCollisionHandler : ICollisionHandler<MarioPlayer, IItem>
    {
        private readonly GameProgress _progress;

        public MarioItemCollisionHandler(GameProgress progress)
        {
            System.ArgumentNullException.ThrowIfNull(progress);
            _progress = progress;
        }

        public void Handle(MarioPlayer player, IItem item, CollisionInfo info)
        {
            if (player.IsDead || player.IsChangingForm || item.IsExpired)
            {
                return;
            }

            if (item is DecoyCoin decoy && !decoy.CanBeCollected)
            {
                return;
            }

            if (item is SwimMushroom)
            {
                player.StartItemSwimming();
                SoundPlayer.Play("Audio/SoundEffects/pipepowerdown");
            }
            else if (item is LifeLossMushroom)
            {
                if (_progress.TryLoseLifeFromItem())
                {
                    SoundPlayer.Play("Audio/SoundEffects/pipepowerdown");
                    if (_progress.Lives == 0)
                    {
                        player.DieFromFall();
                    }
                }
            }
            else if (item is SlowFireFlower)
            {
                player.StartItemSlowdown();
                SoundPlayer.Play("Audio/SoundEffects/pipepowerdown");
            }
            else if (item is Mushroom || item is FireFlowerMushroom)
            {
                _progress.AddScore(1000);
                if (player.IsSmall)
                {
                    SoundPlayer.Play("Audio/SoundEffects/powerup");
                    player.BeginFormTransition(PlayerForm.Super);
                }
                else if (item is FireFlowerMushroom && player.Form != PlayerForm.Fire)
                {
                    SoundPlayer.Play("Audio/SoundEffects/powerup");
                    player.BeginFormTransition(PlayerForm.Fire);
                }
            }
            else if (item is FireFlower)
            {
                _progress.AddScore(1000);
                if (player.Form != PlayerForm.Fire)
                {
                    SoundPlayer.Play("Audio/SoundEffects/powerup");
                    player.BeginFormTransition(PlayerForm.Fire);
                }
            }
            else if (item is FloatingCoin)
            {
                SoundPlayer.Play("Audio/SoundEffects/coin");
                _progress.AddCoin();
            }
            else if (item is OneUpMushroom)
            {
                SoundPlayer.Play("Audio/SoundEffects/1up");
                _progress.AddLife();
                _progress.AddScore(10000);
            }
            else if (item is Star)
            {
                _progress.AddScore(1000);
                player.ActivateStar();
            }
            else
            {
                return;
            }

            // mark the item as collected so Level can remove it
            item.Expire();
        }
    }
}
