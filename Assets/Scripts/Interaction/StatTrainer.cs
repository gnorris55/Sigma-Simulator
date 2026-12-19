using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Gym equipment, a mirror, a book...: a timed activity that raises a permanent stat when it finishes and shows
    /// "+1 Physique". The bench press is one of these.
    /// </summary>
    public class StatTrainer : TimedActivity
    {
        [Header("Training")]
        [SerializeField] PermanentStat stat = PermanentStat.Physique;
        [SerializeField] int amount = 1;

        public PermanentStat Stat => stat;
        public int Amount => amount;

        protected override void OnCompleted(PlayerInteractor player)
        {
            var stats = player.GetComponent<PermanentStats>();
            if (stats == null) return;
            int before = stats.Get(stat);
            stats.Increase(stat, amount);
            int gained = stats.Get(stat) - before;
            HudMessages.Show(gained > 0
                ? $"+{gained} {PermanentStats.DisplayName(stat)}"
                : $"{PermanentStats.DisplayName(stat)} is maxed out");
        }
    }
}
