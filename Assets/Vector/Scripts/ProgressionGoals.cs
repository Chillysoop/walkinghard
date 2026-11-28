using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        // Optional Office metadata. Neither goals nor discovery acknowledgements enter
        // the combat graph, draft RNG, reward weights or frozen journey unlock pool.
        static void NormalizeOfficeGoals(OfficeProfile profile)
        {
            if (!Constellation.Nodes.Any(n => n.item == profile.pinnedGoal)) profile.pinnedGoal = "";
            profile.newPatterns = (profile.newPatterns ?? new List<string>()).Where(profile.unlocks.Contains).Distinct().ToList();
        }
        public string PinnedGoal => office.pinnedGoal ?? "";
        public bool GoalReached => PinnedGoal.Length > 0 && HasConstellation(PinnedGoal);
        public ConstellationNode[] GoalPath
        {
            get
            {
                var path = new List<ConstellationNode>();
                var node = Constellation.Nodes.FirstOrDefault(n => n.item == PinnedGoal);
                while (node != null) { path.Add(node); node = Constellation.Nodes.FirstOrDefault(n => n.item == node.parent); }
                path.Reverse(); return path.ToArray();
            }
        }
        public int GoalCost => GoalPath.Where(n => !HasConstellation(n.item)).Sum(n => n.cost);
        public int GoalSparksRemaining => Math.Max(0, GoalCost - Sparks);
        public bool GoalNeedsSeal => !CompletionSeal && GoalPath.Any(n => n.NeedsSeal && !HasConstellation(n.item));
        public string GoalName => PinnedGoal.Length == 0 ? "Choose a goal on the astral chart" : LoadoutCatalog.Find(PinnedGoal).name;
        public string GoalProgress => PinnedGoal.Length == 0 ? "Pin any locked node to track its path." : GoalReached ? "GOAL REACHED · available in future loot" :
            (GoalSparksRemaining == 0 ? "Spark budget ready" : GoalSparksRemaining + " more Sparks for the path") + (GoalNeedsSeal ? " · Foreman seal needed" : "");
        public bool PinConstellation(string id)
        {
            if (!OfficeOpen || !officeStorageReady || !Constellation.Nodes.Any(n => n.item == id)) return false;
            var next = CopyOffice(); next.pinnedGoal = PinnedGoal == id ? "" : id;
            if (!SaveOffice(next)) return false;
            OfficeMessage = next.pinnedGoal.Length == 0 ? "Goal cleared." : "Goal pinned: " + GoalName + ".";
            return true;
        }
        public bool NewPattern(ItemDefinition item) => ChapterActive && item != null && office.newPatterns.Contains(item.id) &&
            chapterRun.unlocks.Contains(item.id) && !Deck.Items.Any(i => i.def.id == item.id);
        void ClaimNewPattern(ItemDefinition item)
        {
            if (!ChapterActive || item == null || !office.newPatterns.Contains(item.id)) return;
            var next = CopyOffice(); next.newPatterns.Remove(item.id); SaveOffice(next);
        }
        public void OpenGoalChart() { OpenOffice(); if (OfficeOpen) hud.FocusOfficeGoal(); }
    }
    public sealed partial class PrototypeHUD
    {
        internal Rect OfficePinButton(float w, float h) { var r = OfficeDetail(w, h); return new Rect(r.x + 14, r.y + 128, r.width - 28, 27); }
        internal void FocusOfficeGoal()
        {
            int i = Array.FindIndex(Constellation.Nodes, n => n.item == game.PinnedGoal);
            if (i < 0) return;
            officeSelection = i; officeBranch = ConstellationContent.Branch(game.PinnedGoal);
            officeZoom = 1.8f; officePan = -OfficePosition(i); officeDetailScroll = Vector2.zero;
        }
        static readonly string[] OfficeCombinations = {
            "Conductor Wraps → Arc Bolt\nMark with punches; discharge with lightning.",
            "Vector Sling → Pile Knuckles → Impact Lens\nGather foes, launch a staggered target, then profit from body collisions.",
            "Storm Lash → Arc Carbine → Switchboard Helm\nMark a lane; discharge to spread another mark.",
            "Rivet Sabre → Execution Hood → Spur Treads\nFinish wounded foes; a sever staggers nearby survivors.",
            "Dead Letter Pistol → Vent Greaves\nFire the magazine; reloading restores health.",
            "Leech Grips → Reclaim Pulse → Reservoir Coat\nMark, drain life, then turn actual healing into protection.",
            "Repulsor Guard → Warden Visor → Return Spring\nAbsorb a hit; stagger and shove its attacker."
        };
        void DrawGoalRecap(Rect r)
        {
            Box(r, new Color(.035f, .09f, .12f, .95f));
            Label(new Rect(r.x + 12, r.y + 6, r.width - 178, 18), "+" + game.ChapterSparks + " SPARKS THIS RUN · " + game.Sparks + " BANKED", 12, Accent, true);
            Label(new Rect(r.x + 12, r.y + 27, r.width - 178, 21), (game.GoalReached ? "RECOVERED: " : "GOAL: ") + game.GoalName, 16, white, true);
            Label(new Rect(r.x + 12, r.y + 51, r.width - 178, 18), game.GoalProgress, 11, muted);
            if (Button(new Rect(r.xMax - 155, r.y + 18, 143, 37), game.PinnedGoal.Length == 0 ? "CHOOSE GOAL" : "VIEW GOAL", true)) game.OpenGoalChart();
        }
    }
}
