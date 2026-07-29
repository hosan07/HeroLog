using System;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class MissionArtCatalogTests
    {
        private readonly Texture2D[] textures = new Texture2D[21];
        private readonly Sprite[] sprites = new Sprite[21];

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
        public void RuntimeCatalog_ContainsAllArtV008Sprites()
        {
            MissionArtCatalog catalog = MissionArtCatalog.Load();

            Assert.DoesNotThrow(catalog.ValidateOrThrow);
            Assert.That(
                catalog.MissionIcons,
                Has.Length.EqualTo(
                    MissionArtCatalog.ExpectedMissionIds.Length));
            Assert.That(
                catalog.ActivityChests,
                Has.Length.EqualTo(
                    MissionArtCatalog.ExpectedActivityPoints.Length));
            Assert.That(catalog.AchievementMedals, Has.Length.EqualTo(3));
            Assert.That(
                catalog.ClaimFrames,
                Has.Length.EqualTo(MissionArtCatalog.ClaimFrameCount));
        }

        [Test]
        public void MissionIds_MapOneToOneToUniqueIcons()
        {
            MissionArtCatalog catalog = CreateCatalog();

            for (int index = 0;
                 index < MissionArtCatalog.ExpectedMissionIds.Length;
                 index++)
            {
                Assert.That(
                    catalog.GetMissionIcon(
                        MissionArtCatalog.ExpectedMissionIds[index]),
                    Is.SameAs(sprites[index]));
            }
        }

        [Test]
        public void ActivityPoints_MapToExpectedChest()
        {
            MissionArtCatalog catalog = CreateCatalog();

            for (int index = 0;
                 index < MissionArtCatalog.ExpectedActivityPoints.Length;
                 index++)
            {
                Assert.That(
                    catalog.GetActivityChest(
                        MissionArtCatalog.ExpectedActivityPoints[index]),
                    Is.SameAs(
                        sprites[
                            MissionArtCatalog.ExpectedMissionIds.Length +
                            index]));
            }
        }

        [Test]
        public void Validate_RejectsDuplicateMissionIcon()
        {
            MissionArtCatalog catalog = CreateCatalog();
            catalog.MissionIcons[1].sprite =
                catalog.MissionIcons[0].sprite;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void Validate_RejectsMissingClaimFrame()
        {
            MissionArtCatalog catalog = CreateCatalog();
            catalog.ClaimFrames[5] = null;

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void ClaimVfx_DoesNotPlayForFailedOrDuplicateTransaction()
        {
            MissionClaimVfxState state = new MissionClaimVfxState();

            Assert.That(state.TryPlay(false), Is.False);
            Assert.That(state.IsPlaying, Is.False);
            Assert.That(state.PlayCount, Is.Zero);
        }

        [Test]
        public void ClaimVfx_PlaysSixFramesOnceAfterSuccess()
        {
            MissionClaimVfxState state = new MissionClaimVfxState();

            Assert.That(state.TryPlay(true), Is.True);
            for (int index = 0;
                 index < MissionArtCatalog.ClaimFrameCount;
                 index++)
            {
                state.Advance(
                    1f / MissionArtCatalog.ClaimFramesPerSecond);
            }

            Assert.That(state.FrameIndex, Is.EqualTo(5));
            Assert.That(state.IsPlaying, Is.False);
            Assert.That(state.PlayCount, Is.EqualTo(1));
        }

        private MissionArtCatalog CreateCatalog()
        {
            MissionArtCatalog catalog =
                ScriptableObject.CreateInstance<MissionArtCatalog>();
            MissionIconArtEntry[] icons =
                new MissionIconArtEntry[
                    MissionArtCatalog.ExpectedMissionIds.Length];
            int spriteIndex = 0;
            for (int index = 0; index < icons.Length; index++)
            {
                icons[index] = new MissionIconArtEntry
                {
                    missionId = MissionArtCatalog.ExpectedMissionIds[index],
                    sprite = CreateSprite(spriteIndex++)
                };
            }

            MissionActivityArtEntry[] chests =
                new MissionActivityArtEntry[
                    MissionArtCatalog.ExpectedActivityPoints.Length];
            for (int index = 0; index < chests.Length; index++)
            {
                chests[index] = new MissionActivityArtEntry
                {
                    requiredPoints =
                        MissionArtCatalog.ExpectedActivityPoints[index],
                    sprite = CreateSprite(spriteIndex++)
                };
            }

            Sprite[] medals = new Sprite[3];
            for (int index = 0; index < medals.Length; index++)
            {
                medals[index] = CreateSprite(spriteIndex++);
            }

            Sprite[] frames =
                new Sprite[MissionArtCatalog.ClaimFrameCount];
            for (int index = 0; index < frames.Length; index++)
            {
                frames[index] = CreateSprite(spriteIndex++);
            }

            catalog.MissionIcons = icons;
            catalog.ActivityChests = chests;
            catalog.AchievementMedals = medals;
            catalog.ClaimFrames = frames;
            catalog.ValidateOrThrow();
            return catalog;
        }

        private Sprite CreateSprite(int index)
        {
            textures[index] = new Texture2D(2, 2);
            sprites[index] = Sprite.Create(
                textures[index],
                new Rect(0f, 0f, 2f, 2f),
                new Vector2(0.5f, 0.5f));
            return sprites[index];
        }
    }
}
