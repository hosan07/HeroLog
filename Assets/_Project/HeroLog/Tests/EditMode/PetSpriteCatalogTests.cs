using System;
using HeroLog.Pets;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class PetSpriteCatalogTests
    {
        private readonly Texture2D[] textures = new Texture2D[16];
        private readonly Sprite[] sprites = new Sprite[16];

        [TearDown]
        public void TearDown()
        {
            for (int index = 0; index < sprites.Length; index++)
            {
                if (sprites[index] != null)
                {
                    UnityEngine.Object.DestroyImmediate(sprites[index]);
                }

                if (textures[index] != null)
                {
                    UnityEngine.Object.DestroyImmediate(textures[index]);
                }
            }
        }

        [Test]
        public void ExpectedIds_AreExactlyEightAndUnique()
        {
            Assert.That(
                PetSpriteCatalog.ExpectedPetIds,
                Has.Length.EqualTo(8));
            Assert.That(
                PetSpriteCatalog.ExpectedPetIds,
                Is.Unique);
        }

        [Test]
        public void Validate_AcceptsCompleteUniqueCatalog()
        {
            PetSpriteCatalog catalog = CreateCompleteCatalog();

            Assert.DoesNotThrow(catalog.ValidateOrThrow);
            Assert.That(
                catalog.GetIcon("pet_ember_fox"),
                Is.Not.Null);
            Assert.That(
                catalog.GetSummon("pet_star_dragon"),
                Is.Not.Null);
        }

        [Test]
        public void Validate_RejectsMissingEntry()
        {
            PetSpriteCatalog catalog = CreateCompleteCatalog();
            PetSpriteCatalogEntry[] entries = catalog.Entries;
            Array.Resize(ref entries, 7);
            catalog.Entries = entries;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsDuplicatePetId()
        {
            PetSpriteCatalog catalog = CreateCompleteCatalog();
            catalog.Entries[7].petId = catalog.Entries[0].petId;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsMissingSprite()
        {
            PetSpriteCatalog catalog = CreateCompleteCatalog();
            catalog.Entries[3].summon = null;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsSpriteSharedByTwoPets()
        {
            PetSpriteCatalog catalog = CreateCompleteCatalog();
            catalog.Entries[6].icon = catalog.Entries[2].icon;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void RuntimeCatalog_ContainsAllArtV007Sprites()
        {
            PetSpriteCatalog catalog = PetSpriteCatalog.Load();

            Assert.DoesNotThrow(catalog.ValidateOrThrow);
            for (int index = 0;
                 index < PetSpriteCatalog.ExpectedPetIds.Length;
                 index++)
            {
                string petId = PetSpriteCatalog.ExpectedPetIds[index];
                Assert.That(catalog.GetIcon(petId), Is.Not.Null);
                Assert.That(catalog.GetSummon(petId), Is.Not.Null);
            }
        }

        private PetSpriteCatalog CreateCompleteCatalog()
        {
            PetSpriteCatalog catalog =
                ScriptableObject.CreateInstance<PetSpriteCatalog>();
            PetSpriteCatalogEntry[] entries =
                new PetSpriteCatalogEntry[8];
            for (int index = 0; index < entries.Length; index++)
            {
                entries[index] = new PetSpriteCatalogEntry
                {
                    petId = PetSpriteCatalog.ExpectedPetIds[index],
                    icon = CreateSprite(index * 2),
                    summon = CreateSprite(index * 2 + 1)
                };
            }

            catalog.Entries = entries;
            return catalog;
        }

        private Sprite CreateSprite(int index)
        {
            Texture2D texture = new Texture2D(2, 2);
            textures[index] = texture;
            sprites[index] = Sprite.Create(
                texture,
                new Rect(0f, 0f, 2f, 2f),
                new Vector2(0.5f, 0.5f));
            return sprites[index];
        }
    }
}
