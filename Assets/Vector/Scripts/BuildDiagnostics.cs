using System;
using System.Collections.Generic;
using System.Linq;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        // Explicit QA observer only. Counters never influence targets, timings or RNG.
        readonly bool buildDiagnosticsEnabled = Environment.GetCommandLineArgs().Contains("-buildDiagnostics");
        [Serializable] sealed class BuildDiagnostic
        {
            public string id; public int rarity, marks, refreshes, overwritten, discharges, triggered, deliveries, targets, priorStagger, staggerBonusTargets, recentStaggerTargets;
            public float barrierCreated, barrierAbsorbed;
        }
        readonly Dictionary<LoadoutItem, BuildDiagnostic> diagnosticItems = new Dictionary<LoadoutItem, BuildDiagnostic>();
        BuildDiagnostic Diagnostic(LoadoutItem item)
        {
            if (!buildDiagnosticsEnabled || item == null) return null;
            if (!diagnosticItems.TryGetValue(item, out var row)) diagnosticItems[item] = row = new BuildDiagnostic { id = item.def.id, rarity = item.rank };
            return row;
        }
        void DiagnosticMark(LoadoutItem source, Mark previous)
        {
            var row = Diagnostic(source); if (row == null) return;
            row.marks++;
            if (previous.until > Elapsed)
            {
                if (previous.owner == source) row.refreshes++;
                else { var old = Diagnostic(previous.owner); if (old != null) old.overwritten++; }
            }
        }
        void DiagnosticDischarge(LoadoutItem owner)
        {
            var row = Diagnostic(owner); if (row != null) row.discharges++;
            row = Diagnostic(currentCredit?.weapon ?? currentCredit?.item); if (row != null) row.triggered++;
        }
        void DiagnosticDelivery(LoadoutItem host, Enemy[] victims)
        {
            var row = Diagnostic(host); if (row == null) return;
            row.deliveries++; row.targets += victims.Length; row.priorStagger += victims.Count(e => e.stun > 0);
        }
        void DiagnosticBarrier(LoadoutItem host, float capacity) { var row = Diagnostic(host); if (row != null) row.barrierCreated += capacity; }
        BuildDiagnostic[] BuildDiagnostics()
        {
            foreach (var pair in diagnosticItems) { pair.Value.rarity = pair.Key.rank; pair.Value.barrierAbsorbed = ContributionFor(pair.Key).absorption; }
            return diagnosticItems.Values.ToArray();
        }
    }
}
