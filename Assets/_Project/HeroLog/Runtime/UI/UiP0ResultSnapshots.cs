using System;
using System.Collections.Generic;

namespace HeroLog.UI
{
    public readonly struct PetViewSnapshot
    {
        public PetViewSnapshot(
            string petId,
            string petName,
            int level,
            int attack,
            int hp,
            float criticalChance,
            int combatPowerContribution,
            int partyPower,
            int nextEssenceCost,
            int nextGoldCost,
            int essenceBalance,
            int goldBalance,
            bool equipped,
            long saveRevision)
        {
            PetId = petId ?? string.Empty;
            PetName = petName ?? string.Empty;
            Level = level;
            Attack = attack;
            Hp = hp;
            CriticalChance = criticalChance;
            CombatPowerContribution = combatPowerContribution;
            PartyPower = partyPower;
            NextEssenceCost = nextEssenceCost;
            NextGoldCost = nextGoldCost;
            EssenceBalance = essenceBalance;
            GoldBalance = goldBalance;
            Equipped = equipped;
            SaveRevision = saveRevision;
        }

        public string PetId { get; }
        public string PetName { get; }
        public int Level { get; }
        public int Attack { get; }
        public int Hp { get; }
        public float CriticalChance { get; }
        public int CombatPowerContribution { get; }
        public int PartyPower { get; }
        public int NextEssenceCost { get; }
        public int NextGoldCost { get; }
        public int EssenceBalance { get; }
        public int GoldBalance { get; }
        public bool Equipped { get; }
        public long SaveRevision { get; }
    }

    public readonly struct DungeonResultSnapshot
    {
        public DungeonResultSnapshot(
            string resultCode,
            int completedWave,
            float remainingSeconds,
            string selectedSlot,
            string rewardEquipmentInstanceId,
            string rewardEquipmentId,
            string itemName,
            string rarity,
            string iconResourceId,
            string[] partyHpSnapshot,
            bool bossDead,
            string transactionId,
            long saveRevision)
        {
            ResultCode = resultCode ?? string.Empty;
            CompletedWave = completedWave;
            RemainingSeconds = remainingSeconds;
            SelectedSlot = selectedSlot ?? string.Empty;
            RewardEquipmentInstanceId =
                rewardEquipmentInstanceId ?? string.Empty;
            RewardEquipmentId = rewardEquipmentId ?? string.Empty;
            ItemName = itemName ?? string.Empty;
            Rarity = rarity ?? string.Empty;
            IconResourceId = iconResourceId ?? string.Empty;
            PartyHpSnapshot =
                partyHpSnapshot ?? Array.Empty<string>();
            BossDead = bossDead;
            TransactionId = transactionId ?? string.Empty;
            SaveRevision = saveRevision;
        }

        public string ResultCode { get; }
        public int CompletedWave { get; }
        public float RemainingSeconds { get; }
        public string SelectedSlot { get; }
        public string RewardEquipmentInstanceId { get; }
        public string RewardEquipmentId { get; }
        public string ItemName { get; }
        public string Rarity { get; }
        public string IconResourceId { get; }
        public string[] PartyHpSnapshot { get; }
        public bool BossDead { get; }
        public string TransactionId { get; }
        public long SaveRevision { get; }
        public bool HasReward =>
            !string.IsNullOrWhiteSpace(RewardEquipmentId);
    }

    public readonly struct GoldMineResultSnapshot
    {
        public GoldMineResultSnapshot(
            string resultCode,
            int currentWave,
            int completedWave,
            int securedGold,
            float remainingSeconds,
            string[] partyHpSnapshot,
            bool bossDead,
            string transactionId,
            long saveRevision)
        {
            ResultCode = resultCode ?? string.Empty;
            CurrentWave = currentWave;
            CompletedWave = completedWave;
            SecuredGold = securedGold;
            RemainingSeconds = remainingSeconds;
            PartyHpSnapshot =
                partyHpSnapshot ?? Array.Empty<string>();
            BossDead = bossDead;
            TransactionId = transactionId ?? string.Empty;
            SaveRevision = saveRevision;
        }

        public string ResultCode { get; }
        public int CurrentWave { get; }
        public int CompletedWave { get; }
        public int SecuredGold { get; }
        public float RemainingSeconds { get; }
        public string[] PartyHpSnapshot { get; }
        public bool BossDead { get; }
        public string TransactionId { get; }
        public long SaveRevision { get; }
    }

    public sealed class TransactionalConfirmationState
    {
        public bool IsOpen { get; private set; }
        public string TransactionId { get; private set; } =
            string.Empty;
        public int ConfirmedCount { get; private set; }

        public bool Open(string transactionId)
        {
            if (IsOpen || string.IsNullOrWhiteSpace(transactionId))
            {
                return false;
            }

            TransactionId = transactionId;
            IsOpen = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            TransactionId = string.Empty;
            return true;
        }

        public bool TryConfirm(Func<string, bool> commit)
        {
            if (!IsOpen || commit == null)
            {
                return false;
            }

            string transactionId = TransactionId;
            IsOpen = false;
            TransactionId = string.Empty;
            bool committed = commit(transactionId);
            if (committed)
            {
                ConfirmedCount++;
            }

            return committed;
        }
    }

    public sealed class ResultVfxGate
    {
        private readonly HashSet<string> playedTransactions =
            new HashSet<string>(StringComparer.Ordinal);

        public int PlayCount => playedTransactions.Count;

        public bool TryPlay(
            string transactionId,
            bool transactionCommitted,
            bool duplicate,
            bool recovered)
        {
            if (!transactionCommitted ||
                duplicate ||
                recovered ||
                string.IsNullOrWhiteSpace(transactionId))
            {
                return false;
            }

            return playedTransactions.Add(transactionId);
        }
    }
}
