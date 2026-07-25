namespace HeroLog.Combat
{
    public readonly struct DualLaneBattleStepResult
    {
        public DualLaneBattleStepResult(
            int attackCount,
            int defeatedMonsters,
            bool stageAdvanced,
            int lastTargetId,
            int lastHitMonsterId,
            int lastDefeatedMonsterId,
            int lastRespawnedMonsterId,
            int respawnedMonsterMask)
        {
            AttackCount = attackCount;
            DefeatedMonsters = defeatedMonsters;
            StageAdvanced = stageAdvanced;
            LastTargetId = lastTargetId;
            LastHitMonsterId = lastHitMonsterId;
            LastDefeatedMonsterId = lastDefeatedMonsterId;
            LastRespawnedMonsterId = lastRespawnedMonsterId;
            RespawnedMonsterMask = respawnedMonsterMask;
        }

        public int AttackCount { get; }

        public int DefeatedMonsters { get; }

        public bool StageAdvanced { get; }

        public int LastTargetId { get; }

        public int LastHitMonsterId { get; }

        public int LastDefeatedMonsterId { get; }

        public int LastRespawnedMonsterId { get; }

        public int RespawnedMonsterMask { get; }

        public bool WasMonsterRespawned(int monsterId)
        {
            if (monsterId <= 0 || monsterId > 31)
            {
                return false;
            }

            return (RespawnedMonsterMask & (1 << (monsterId - 1))) != 0;
        }
    }
}
