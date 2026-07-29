using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.Pets
{
    [Serializable]
    public sealed class PetSpriteCatalogEntry
    {
        public string petId = string.Empty;
        public Sprite icon;
        public Sprite summon;
    }

    [CreateAssetMenu(
        fileName = "PetSpriteCatalog_v007",
        menuName = "HERO LOG/Pet Sprite Catalog")]
    public sealed class PetSpriteCatalog : ScriptableObject
    {
        public const string ResourcePath = "UI/PetSpriteCatalog_v007";

        public static readonly string[] ExpectedPetIds =
        {
            "pet_moss_slime",
            "pet_acorn_squirrel",
            "pet_lantern_owl",
            "pet_shell_turtle",
            "pet_ember_fox",
            "pet_moon_cat",
            "pet_sun_griffin",
            "pet_star_dragon"
        };

        [SerializeField]
        private PetSpriteCatalogEntry[] entries =
            Array.Empty<PetSpriteCatalogEntry>();

        private Dictionary<string, PetSpriteCatalogEntry> lookup;

        public PetSpriteCatalogEntry[] Entries
        {
            get => entries;
            set
            {
                entries = value ?? Array.Empty<PetSpriteCatalogEntry>();
                lookup = null;
            }
        }

        public static PetSpriteCatalog Load()
        {
            PetSpriteCatalog catalog =
                Resources.Load<PetSpriteCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"펫 Sprite Catalog를 찾을 수 없습니다: {ResourcePath}");
            }

            catalog.ValidateOrThrow();
            return catalog;
        }

        public bool TryGet(
            string petId,
            out PetSpriteCatalogEntry entry)
        {
            EnsureLookup();
            return lookup.TryGetValue(petId ?? string.Empty, out entry);
        }

        public Sprite GetIcon(string petId)
        {
            return Get(petId).icon;
        }

        public Sprite GetSummon(string petId)
        {
            return Get(petId).summon;
        }

        public void ValidateOrThrow()
        {
            if (entries == null ||
                entries.Length != ExpectedPetIds.Length)
            {
                throw new InvalidOperationException(
                    $"펫 Sprite Catalog는 {ExpectedPetIds.Length}개 항목이어야 합니다.");
            }

            HashSet<string> expected = new HashSet<string>(
                ExpectedPetIds,
                StringComparer.Ordinal);
            HashSet<string> found = new HashSet<string>(
                StringComparer.Ordinal);
            for (int index = 0; index < entries.Length; index++)
            {
                PetSpriteCatalogEntry entry = entries[index];
                if (entry == null ||
                    string.IsNullOrWhiteSpace(entry.petId) ||
                    !expected.Contains(entry.petId) ||
                    !found.Add(entry.petId) ||
                    entry.icon == null ||
                    entry.summon == null)
                {
                    throw new InvalidOperationException(
                        $"펫 Sprite Catalog 항목 {index}가 올바르지 않습니다.");
                }
            }

            if (found.Count != expected.Count)
            {
                throw new InvalidOperationException(
                    "펫 Sprite Catalog에 누락된 pet_id가 있습니다.");
            }

            HashSet<Sprite> icons = new HashSet<Sprite>();
            HashSet<Sprite> summons = new HashSet<Sprite>();
            for (int index = 0; index < entries.Length; index++)
            {
                if (!icons.Add(entries[index].icon) ||
                    !summons.Add(entries[index].summon))
                {
                    throw new InvalidOperationException(
                        "둘 이상의 pet_id가 같은 Sprite를 참조합니다.");
                }
            }
        }

        private PetSpriteCatalogEntry Get(string petId)
        {
            if (!TryGet(petId, out PetSpriteCatalogEntry entry))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(petId),
                    $"등록되지 않은 펫 Sprite ID입니다: {petId}");
            }

            return entry;
        }

        private void EnsureLookup()
        {
            if (lookup != null)
            {
                return;
            }

            ValidateOrThrow();
            lookup = new Dictionary<string, PetSpriteCatalogEntry>(
                StringComparer.Ordinal);
            for (int index = 0; index < entries.Length; index++)
            {
                lookup.Add(entries[index].petId, entries[index]);
            }
        }
    }
}
