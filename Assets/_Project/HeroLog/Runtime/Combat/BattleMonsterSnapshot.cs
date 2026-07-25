namespace HeroLog.Combat
{
    public readonly struct BattleMonsterSnapshot
    {
        public BattleMonsterSnapshot(
            int id,
            MonsterSide side,
            float normalizedDistance,
            int health,
            int maxHealth)
        {
            Id = id;
            Side = side;
            NormalizedDistance = normalizedDistance;
            Health = health;
            MaxHealth = maxHealth;
        }

        public int Id { get; }

        public MonsterSide Side { get; }

        public float NormalizedDistance { get; }

        public int Health { get; }

        public int MaxHealth { get; }

        public float HealthRatio => Health / (float)MaxHealth;
    }
}
