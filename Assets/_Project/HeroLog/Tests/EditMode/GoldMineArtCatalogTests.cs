using System;
using System.Linq;
using HeroLog.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class GoldMineArtCatalogTests
    {
        private const string GoldSlimeFolder =
            "Assets/_Project/HeroLog/Art/Monsters/GoldMine/GoldSlime/v011";
        private const string GolemFolder =
            "Assets/_Project/HeroLog/Art/Monsters/GoldMine/GildedGolem/v011";
        private const string VfxFolder =
            "Assets/_Project/HeroLog/Art/VFX/GoldMine/v011";

        [Test]
        public void ProductionCatalog_LoadsAndValidatesAllArt()
        {
            GoldMineArtCatalog catalog =
                GoldMineArtCatalog.Load();

            Assert.That(catalog.BattleBackground, Is.Not.Null);
            Assert.That(catalog.EntryIcon, Is.Not.Null);
            Assert.That(catalog.RewardIcon, Is.Not.Null);
            Assert.That(catalog.GoldSlimeMove.Length, Is.EqualTo(6));
            Assert.That(catalog.GildedGolemDeath.Length, Is.EqualTo(8));
            Assert.That(catalog.CheckpointFrames.Length, Is.EqualTo(4));
            Assert.That(catalog.ClearFrames.Length, Is.EqualTo(6));
        }

        [Test]
        public void Catalog_RejectsMissingRequiredSprites()
        {
            GoldMineArtCatalog catalog =
                ScriptableObject.CreateInstance<GoldMineArtCatalog>();

            Assert.Throws<InvalidOperationException>(
                catalog.ValidateOrThrow);
        }

        [Test]
        public void MonsterMapping_UsesGoldSlimeAndGildedGolemSets()
        {
            GoldMineArtCatalog catalog = GoldMineArtCatalog.Load();

            Assert.That(
                catalog.GetMonsterFrames(
                    GoldMineMonsterKind.GoldSlime,
                    GoldMineMonsterAnimation.Attack),
                Is.SameAs(catalog.GoldSlimeAttack));
            Assert.That(
                catalog.GetMonsterFrames(
                    GoldMineMonsterKind.GildedGolem,
                    GoldMineMonsterAnimation.Death),
                Is.SameAs(catalog.GildedGolemDeath));
            Assert.That(
                catalog.GetMonsterFrames(
                    GoldMineMonsterKind.MineRaider,
                    GoldMineMonsterAnimation.Move),
                Is.Empty);
        }

        [Test]
        public void DeathFrame_HoldsLastFrameWhenNotLooping()
        {
            GoldMineArtCatalog catalog = GoldMineArtCatalog.Load();
            Sprite last = catalog.GildedGolemDeath[
                GoldMineArtCatalog.GildedGolemDeathFrameCount - 1];

            Assert.That(
                catalog.GetFrame(
                    catalog.GildedGolemDeath,
                    99f,
                    GoldMineArtCatalog.GildedGolemDeathFps,
                    loop: false),
                Is.SameAs(last));
        }

        [TestCase(false, false, true, false, GoldMineRewardVfx.None)]
        [TestCase(true, true, true, false, GoldMineRewardVfx.None)]
        [TestCase(true, false, false, false, GoldMineRewardVfx.None)]
        [TestCase(true, false, true, false,
            GoldMineRewardVfx.Checkpoint)]
        [TestCase(true, false, true, true, GoldMineRewardVfx.Clear)]
        public void RewardVfx_OnlyFollowsSuccessfulUniqueRewardSave(
            bool persisted,
            bool duplicate,
            bool hasReward,
            bool cleared,
            GoldMineRewardVfx expected)
        {
            Assert.That(
                GoldMineArtCatalog.SelectRewardVfx(
                    persisted,
                    duplicate,
                    hasReward,
                    cleared),
                Is.EqualTo(expected));
        }

        [Test]
        public void FpsMapping_MatchesArtV011Readme()
        {
            Assert.That(
                GoldMineArtCatalog.GetFramesPerSecond(
                    GoldMineMonsterKind.GoldSlime,
                    GoldMineMonsterAnimation.Move),
                Is.EqualTo(10f));
            Assert.That(
                GoldMineArtCatalog.GetFramesPerSecond(
                    GoldMineMonsterKind.GoldSlime,
                    GoldMineMonsterAnimation.Attack),
                Is.EqualTo(12f));
            Assert.That(
                GoldMineArtCatalog.GetFramesPerSecond(
                    GoldMineMonsterKind.GildedGolem,
                    GoldMineMonsterAnimation.Idle),
                Is.EqualTo(8f));
            Assert.That(
                GoldMineArtCatalog.GetFramesPerSecond(
                    GoldMineMonsterKind.GildedGolem,
                    GoldMineMonsterAnimation.Death),
                Is.EqualTo(10f));
            Assert.That(
                GoldMineArtCatalog.RewardVfxFps,
                Is.EqualTo(12f));
        }

        [TestCase(
            GoldSlimeFolder + "/gold-slime-move-6f-v011.png",
            6, 256, 0.08f)]
        [TestCase(
            GoldSlimeFolder + "/gold-slime-hit-4f-v011.png",
            4, 256, 0.08f)]
        [TestCase(
            GolemFolder + "/gilded-golem-idle-6f-v011.png",
            6, 264, 0.08f)]
        [TestCase(
            GolemFolder + "/gilded-golem-death-8f-v011.png",
            8, 198, 0.08f)]
        [TestCase(
            VfxFolder + "/gold-checkpoint-4f-v011.png",
            4, 256, 0.5f)]
        [TestCase(
            VfxFolder + "/gold-mine-clear-6f-v011.png",
            6, 256, 0.5f)]
        public void ImportedSheets_HaveExpectedSlicesAndPivot(
            string path,
            int expectedCount,
            int expectedWidth,
            float expectedPivotY)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .ToArray();

            Assert.That(sprites.Length, Is.EqualTo(expectedCount));
            Assert.That(sprites[0].rect.width, Is.EqualTo(expectedWidth));
            Assert.That(
                sprites[0].pivot.y / sprites[0].rect.height,
                Is.EqualTo(expectedPivotY).Within(0.001f));
        }

        [TestCase(
            "Assets/_Project/HeroLog/Art/Backgrounds/GoldMine/v011/gold-mine-bg-v011.png")]
        [TestCase(
            "Assets/_Project/HeroLog/Art/UI/Dungeon/GoldMine/v011/gold-mine-icon-v011.png")]
        [TestCase(
            "Assets/_Project/HeroLog/Art/UI/Dungeon/GoldMine/v011/gold-reward-pile-v011.png")]
        public void SingleSprites_UseMobileSafeImportSettings(string path)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;

            Assert.That(importer, Is.Not.Null);
            Assert.That(
                importer.spriteImportMode,
                Is.EqualTo(SpriteImportMode.Single));
            Assert.That(importer.mipmapEnabled, Is.False);
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear));
            Assert.That(importer.wrapMode, Is.EqualTo(TextureWrapMode.Clamp));
            Assert.That(
                importer.textureCompression,
                Is.EqualTo(TextureImporterCompression.Uncompressed));
        }
    }
}
