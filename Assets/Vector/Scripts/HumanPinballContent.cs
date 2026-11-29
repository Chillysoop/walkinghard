namespace VectorGame
{
    public static class HumanPinballContent
    {
        public const string Id="ricochetcore";
        public static readonly ItemDefinition Core=new ItemDefinition(Id,"Ricochet Core",ItemKind.Rig,
            "A body impact rebounds the launched body toward another visible enemy. Its next impact gains bonus damage.",
            "Rebound bonus +15% and target reach +0.15m per rarity step. Still one rebound per originating action.")
        {signature=Signature.RicochetCore,effect=new EffectProfile(8,5,0),tags="launch collision vector hammer",
            tradeoff="Needs another unhit enemy with a clear path. Shares the original six-hit/two-hop cascade; no teleport, new launch trigger or extra collision budget. Missed rebounds deal no bonus."};
        public const string Short="Body impacts rebound toward another foe.";
    }
}
