using System;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class MageArtCatalogTests
    {
        [Test]
        public void ProductionCatalog_LoadsEveryArtV009Resource()
        {
            MageArtCatalog catalog = MageArtCatalog.Load();

            Assert.That(catalog.JoinCutout, Is.Not.Null);
            Assert.That(catalog.Portrait, Is.Not.Null);
            Assert.That(
                catalog.EquipmentSlots,
                Has.Length.EqualTo(MageArtCatalog.EquipmentSlotCount));
            Assert.That(
                catalog.StarlightBurstFrames,
                Has.Length.EqualTo(
                    MageArtCatalog.StarlightBurstFrameCount));
        }

        [Test]
        public void SkillIds_MapToThreeDistinctFinalIcons()
        {
            MageArtCatalog catalog = MageArtCatalog.Load();
            Sprite[] sprites =
                new Sprite[MageArtCatalog.ExpectedSkillIconIds.Length];
            for (int index = 0; index < sprites.Length; index++)
            {
                Assert.That(
                    catalog.TryGetSkillIcon(
                        MageArtCatalog.ExpectedSkillIconIds[index],
                        out sprites[index]),
                    Is.True);
                Assert.That(sprites[index], Is.Not.Null);
            }

            Assert.That(sprites[0], Is.Not.SameAs(sprites[1]));
            Assert.That(sprites[1], Is.Not.SameAs(sprites[2]));
            Assert.That(sprites[0], Is.Not.SameAs(sprites[2]));
        }

        [Test]
        public void UnknownSkillId_ReturnsFalse()
        {
            MageArtCatalog catalog = MageArtCatalog.Load();

            Assert.That(
                catalog.TryGetSkillIcon("skill_unknown", out Sprite sprite),
                Is.False);
            Assert.That(sprite, Is.Null);
        }

        [Test]
        public void FrameSelection_LoopsRunAndClampsDeath()
        {
            MageArtCatalog catalog = MageArtCatalog.Load();

            Sprite run = catalog.GetFrame(
                catalog.RunFrames,
                0.5f,
                MageArtCatalog.RunFramesPerSecond,
                loop: true);
            Sprite death = catalog.GetFrame(
                catalog.DeathFrames,
                999f,
                MageArtCatalog.DeathFramesPerSecond,
                loop: false);

            Assert.That(run, Is.SameAs(catalog.RunFrames[0]));
            Assert.That(
                death,
                Is.SameAs(
                    catalog.DeathFrames[
                        MageArtCatalog.DeathFrameCount - 1]));
        }

        [Test]
        public void EquipmentSlots_AreNineDistinctSpritesInRowMajorOrder()
        {
            MageArtCatalog catalog = MageArtCatalog.Load();

            for (int index = 0;
                 index < MageArtCatalog.EquipmentSlotCount;
                 index++)
            {
                Assert.That(
                    catalog.GetEquipmentSlot(index),
                    Is.SameAs(catalog.EquipmentSlots[index]));
                for (int other = index + 1;
                     other < MageArtCatalog.EquipmentSlotCount;
                     other++)
                {
                    Assert.That(
                        catalog.EquipmentSlots[index],
                        Is.Not.SameAs(
                            catalog.EquipmentSlots[other]));
                }
            }
        }

        [Test]
        public void InvalidCatalog_RejectsMissingFrames()
        {
            MageArtCatalog catalog =
                ScriptableObject.CreateInstance<MageArtCatalog>();
            try
            {
                catalog.IdleFrames = Array.Empty<Sprite>();

                Assert.That(
                    () => catalog.ValidateOrThrow(),
                    Throws.TypeOf<InvalidOperationException>());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(catalog);
            }
        }

    }
}
