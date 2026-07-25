namespace HeroLog.Combat
{
    public readonly struct BattleMonsterSnapshot
    {
        public BattleMonsterSnapshot(
            int id,
            MonsterSide side,
            float normalizedDistance,
            int health,
            int maxHealth,
            MonsterLifecycleState lifecycleState,
            float transitionProgress)
        {
            Id = id;
            Side = side;
            NormalizedDistance = normalizedDistance;
            Health = health;
            MaxHealth = maxHealth;
            LifecycleState = lifecycleState;
            TransitionProgress = transitionProgress;
        }

        public int Id { get; }

        public MonsterSide Side { get; }

        public float NormalizedDistance { get; }

        public int Health { get; }

        public int MaxHealth { get; }

        public MonsterLifecycleState LifecycleState { get; }

        public float TransitionProgress { get; }

        public bool IsTargetable => LifecycleState == MonsterLifecycleState.Alive;

        public float HealthRatio => MaxHealth > 0
            ? Health / (float)MaxHealth
            : 0f;
    }
}
