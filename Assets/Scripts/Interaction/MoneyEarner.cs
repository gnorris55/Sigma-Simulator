using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// A timed activity that pays out: the day trading desk, later shifts at Work. Pays a random amount between
    /// min and max (whole dollars) into the player's <see cref="Wallet"/> and shows "+$45".
    /// </summary>
    public class MoneyEarner : TimedActivity
    {
        [Header("Pay")]
        [SerializeField, Min(0)] int minPay = 20;
        [SerializeField, Min(0)] int maxPay = 90;
        [Tooltip("Optional flavour lines; one is picked at random and shown under the payout.")]
        [SerializeField] string[] flavour;

        public int LastPay { get; private set; }

        protected override void OnCompleted(PlayerInteractor player)
        {
            var wallet = player.GetComponent<Wallet>();
            if (wallet == null) return;
            LastPay = Random.Range(minPay, Mathf.Max(minPay, maxPay) + 1);
            wallet.AddDollars(LastPay);
            HudMessages.Show("+" + Wallet.Format(LastPay * 100L), new Color(0.45f, 0.95f, 0.55f));
            if (flavour != null && flavour.Length > 0)
                HudMessages.Show(flavour[Random.Range(0, flavour.Length)], new Color(1f, 1f, 1f, 0.85f));
        }
    }
}
