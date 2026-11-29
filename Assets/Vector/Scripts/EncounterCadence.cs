using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        int waveEntryBeat;
        static readonly int[][] EntryPatterns={
            new[]{2,2,0,2,2,1},new[]{0,2,1,2},new[]{2,2,0,1},new[]{0,1,0,1,2},
            new[]{2,2,2,0,1},new[]{0,0,1,1,2},new[]{2,0,1,2,1,0},new[]{2}};
        int NextFormationEntry()
        {
            int ordinal=entryTurn++;
            if(CurrentFormation!=null)return CurrentFormation.Beat(routeSpawn).entry;
            if(!BalanceOverrides.EncounterRhythm)return ordinal%3;
            var pattern=RegionalWave?.entries??EntryPatterns[JourneyActive?(Wave-1)%7:Mathf.Clamp(Wave-1,0,7)];return DistrictEntry(pattern[ordinal%pattern.Length],ordinal);
        }
        float FormationInterval()
        {
            if(CurrentFormation!=null){float gap=CurrentFormation.Beat(routeSpawn-1).gap;return reviewLockGap&&CurrentFormation==Floodworks.Fights[0]&&gap==3?3.5f:gap;}
            if(!BalanceOverrides.EncounterRhythm||Wave<4||!JourneyActive&&Wave>=8)return 1;
            if(JourneyActive)return DistrictEncounters.Gap(District,waveEntryBeat++);
            // Three shorter gaps and one breath: mean interval remains exactly one.
            return ++waveEntryBeat%4==0?1.75f:.75f;
        }
    }
}
