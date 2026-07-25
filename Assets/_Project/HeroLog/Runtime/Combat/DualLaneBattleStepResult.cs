namespace HeroLog.Combat
{
    public readonly struct DualLaneBattleStepResult
    {
        public DualLaneBattleStepResult(
            int attackCount,
            int defeatedMonsters,
            bool stageAdvanced,
            int lastTargetId)
        {
            AttackCount = attackCount;
            DefeatedMonsters = defeatedMonsters;
            StageAdvanced = stageAdvanced;
            LastTargetId = lastTargetId;
        }

        public int AttackCount { get; }

        public int DefeatedMonsters { get; }

        public bool StageAdvanced { get; }

        public int LastTargetId { get; }
    }
}
