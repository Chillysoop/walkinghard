using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        // Bonus eligibility is independent of movement/attack interruption duration.
        void RememberStagger(Enemy enemy, float acceptedSeconds)
        {
            if (acceptedSeconds > 0 && enemy.deathAge < 0 && enemy.health > 0)
                enemy.salvoStaggerUntil = Elapsed + 1.5f;
        }
        bool SalvoEligible(Enemy enemy) => enemy.deathAge < 0 &&
            (enemy.stun > 0 || BalanceOverrides.SalvoWindow > 0 && enemy.salvoStaggerUntil > Elapsed);
        void ObserveSalvoBonus(LoadoutItem host, Enemy enemy)
        {
            var row = Diagnostic(host); if (row == null) return;
            row.staggerBonusTargets++;
            if (enemy.stun <= 0) row.recentStaggerTargets++;
        }
    }
}
