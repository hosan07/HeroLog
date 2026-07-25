namespace HeroLog.Combat
{
    public readonly struct BattleStepResult
    {
        public BattleStepResult(int attackCount, int defeatedMonsters, bool stageAdvanced)
        {
            AttackCount = attackCount;
            DefeatedMonsters = defeatedMonsters;
            StageAdvanced = stageAdvanced;
        }

        public int AttackCount { get; }

        public int DefeatedMonsters { get; }

        public bool StageAdvanced { get; }
    }
}
