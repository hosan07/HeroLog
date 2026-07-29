using System;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class EquipmentDungeonArtCatalogTests
    {
        private readonly Texture2D[] textures = new Texture2D[8];
        private readonly Sprite[] sprites = new Sprite[8];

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
        public void Validate_AcceptsCompleteArtV006Catalog()
        {
            EquipmentDungeonArtCatalog catalog = CreateCatalog();

            Assert.DoesNotThrow(catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsMissingBackground()
        {
            EquipmentDungeonArtCatalog catalog = CreateCatalog();
            catalog.BattleBackground = null;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsWrongClearFrameCount()
        {
            EquipmentDungeonArtCatalog catalog = CreateCatalog();
            Sprite[] frames = catalog.ClearFrames;
            Array.Resize(
                ref frames,
                EquipmentDungeonArtCatalog.ClearFrameCount - 1);
            catalog.ClearFrames = frames;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsDuplicateClearFrame()
        {
            EquipmentDungeonArtCatalog catalog = CreateCatalog();
            catalog.ClearFrames[5] = catalog.ClearFrames[0];

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void RuntimeCatalog_ContainsAllArtV006Sprites()
        {
            EquipmentDungeonArtCatalog catalog =
                EquipmentDungeonArtCatalog.Load();

            Assert.DoesNotThrow(catalog.ValidateOrThrow);
            Assert.That(catalog.BattleBackground, Is.Not.Null);
            Assert.That(catalog.TicketIcon, Is.Not.Null);
            Assert.That(
                catalog.ClearFrames,
                Has.Length.EqualTo(
                    EquipmentDungeonArtCatalog.ClearFrameCount));
        }

        private EquipmentDungeonArtCatalog CreateCatalog()
        {
            EquipmentDungeonArtCatalog catalog =
                ScriptableObject.CreateInstance<
                    EquipmentDungeonArtCatalog>();
            catalog.BattleBackground = CreateSprite(0);
            catalog.TicketIcon = CreateSprite(1);
            Sprite[] frames =
                new Sprite[EquipmentDungeonArtCatalog.ClearFrameCount];
            for (int index = 0; index < frames.Length; index++)
            {
                frames[index] = CreateSprite(index + 2);
            }

            catalog.ClearFrames = frames;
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
