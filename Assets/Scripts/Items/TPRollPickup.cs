using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Items
{
    public class TPRollPickup : Pickup
    {
        protected override void Start()
        {
            base.Start();
            Score = GameConfig.ScoreTP;
            var sr = GetComponent<UnityEngine.SpriteRenderer>();
            sr.sprite = SpriteFactory.TPRoll();
        }

        protected override void OnCollect(PlayerController player)
        {
            GameManager.Instance.AddTP();
            AudioManager.Instance?.Play(Sfx.Coin);
        }
    }
}
