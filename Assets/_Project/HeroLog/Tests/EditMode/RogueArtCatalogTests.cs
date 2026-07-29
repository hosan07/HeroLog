using System;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class RogueArtCatalogTests
    {
        [Test]
        public void ProductionCatalog_LoadsEveryArtV010Resource()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();

            Assert.That(catalog.JoinCutout, Is.Not.Null);
            Assert.That(catalog.Portrait, Is.Not.Null);
            Assert.That(catalog.Stage05Background, Is.Not.Null);
            Assert.That(
                catalog.IdleFrames,
                Has.Length.EqualTo(RogueArtCatalog.IdleFrameCount));
            Assert.That(
                catalog.AttackFrames,
                Has.Length.EqualTo(RogueArtCatalog.AttackFrameCount));
            Assert.That(
                catalog.DeathFrames,
                Has.Length.EqualTo(RogueArtCatalog.DeathFrameCount));
            Assert.That(
                catalog.TwinDaggerTrailFrames,
                Has.Length.EqualTo(
                    RogueArtCatalog.TwinDaggerTrailFrameCount));
            Assert.That(
                catalog.ShadowAssaultFrames,
                Has.Length.EqualTo(
                    RogueArtCatalog.ShadowAssaultFrameCount));
            Assert.That(
                catalog.SmokeStepFrames,
                Has.Length.EqualTo(
                    RogueArtCatalog.SmokeStepFrameCount));
        }

        [Test]
        public void SkillIds_MapToThreeDistinctFinalIcons()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();
            Sprite[] sprites =
                new Sprite[RogueArtCatalog.ExpectedSkillIconIds.Length];
            for (int index = 0; index < sprites.Length; index++)
            {
                Assert.That(
                    catalog.TryGetSkillIcon(
                        RogueArtCatalog.ExpectedSkillIconIds[index],
                        out sprites[index]),
                    Is.True);
                Assert.That(sprites[index], Is.Not.Null);
            }

            Assert.That(sprites[0], Is.Not.SameAs(sprites[1]));
            Assert.That(sprites[1], Is.Not.SameAs(sprites[2]));
            Assert.That(sprites[0], Is.Not.SameAs(sprites[2]));
        }

        [Test]
        public void AttackImpactFrames_AreThirdAndSixthFrames()
        {
            Assert.That(
                RogueArtCatalog.IsAttackImpactFrame(2),
                Is.True);
            Assert.That(
                RogueArtCatalog.IsAttackImpactFrame(5),
                Is.True);
            Assert.That(
                RogueArtCatalog.IsAttackImpactFrame(1),
                Is.False);
            Assert.That(
                RogueArtCatalog.IsAttackImpactFrame(6),
                Is.False);
        }

        [Test]
        public void AttackFrameSelection_ClampsAtFinalFrame()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();

            Assert.That(
                catalog.GetAttackFrameIndex(0.125f),
                Is.EqualTo(2));
            Assert.That(
                catalog.GetAttackFrameIndex(0.3125f),
                Is.EqualTo(5));
            Assert.That(
                catalog.GetAttackFrameIndex(999f),
                Is.EqualTo(RogueArtCatalog.AttackFrameCount - 1));
        }

        [Test]
        public void AnimationState_DeathHoldsAndSafeReturnRestoresIdle()
        {
            Assert.That(
                RogueArtCatalog.SelectAnimationState(
                    isAlive: false,
                    hasHitReaction: true,
                    isAttacking: true,
                    isSafeReturnIdle: true,
                    hasTarget: true),
                Is.EqualTo(RogueAnimationState.Death));
            Assert.That(
                RogueArtCatalog.SelectAnimationState(
                    isAlive: true,
                    hasHitReaction: false,
                    isAttacking: false,
                    isSafeReturnIdle: true,
                    hasTarget: true),
                Is.EqualTo(RogueAnimationState.Idle));
            Assert.That(
                RogueArtCatalog.SelectAnimationState(
                    isAlive: true,
                    hasHitReaction: false,
                    isAttacking: false,
                    isSafeReturnIdle: false,
                    hasTarget: true),
                Is.EqualTo(RogueAnimationState.Run));
        }

        [Test]
        public void FrameSelection_LoopsRunAndClampsDeath()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();

            Sprite run = catalog.GetFrame(
                catalog.RunFrames,
                0.5f,
                RogueArtCatalog.RunFramesPerSecond,
                loop: true);
            Sprite death = catalog.GetFrame(
                catalog.DeathFrames,
                999f,
                RogueArtCatalog.DeathFramesPerSecond,
                loop: false);

            Assert.That(run, Is.SameAs(catalog.RunFrames[0]));
            Assert.That(
                death,
                Is.SameAs(
                    catalog.DeathFrames[
                        RogueArtCatalog.DeathFrameCount - 1]));
        }

        [Test]
        public void EquipmentSlots_AreNineDistinctSpritesInRowMajorOrder()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();

            for (int index = 0;
                 index < RogueArtCatalog.EquipmentSlotCount;
                 index++)
            {
                Assert.That(
                    catalog.GetEquipmentSlot(index),
                    Is.SameAs(catalog.EquipmentSlots[index]));
                for (int other = index + 1;
                     other < RogueArtCatalog.EquipmentSlotCount;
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
        public void UnknownSkillId_ReturnsFalse()
        {
            RogueArtCatalog catalog = RogueArtCatalog.Load();

            Assert.That(
                catalog.TryGetSkillIcon(
                    "skill_unknown",
                    out Sprite sprite),
                Is.False);
            Assert.That(sprite, Is.Null);
        }

        [Test]
        public void InvalidCatalog_RejectsMissingArt()
        {
            RogueArtCatalog catalog =
                ScriptableObject.CreateInstance<RogueArtCatalog>();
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
