using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Items
{
    public class StarPickup : Pickup
    {
        protected override void Start()
        {
            base.Start();
            Score = GameConfig.ScoreStar;
            var sr = GetComponent<UnityEngine.SpriteRenderer>();
            sr.sprite = SpriteFactory.Star();
        }

        protected override void OnCollect(PlayerController player)
        {
            GameManager.Instance.ApplyShield(GameConfig.StarShield);
            AudioManager.Instance?.Play(Sfx.ShieldOn);
        }
    }
}
