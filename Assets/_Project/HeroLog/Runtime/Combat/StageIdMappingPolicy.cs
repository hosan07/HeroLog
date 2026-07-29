using System;

namespace HeroLog.Combat
{
    public static class StageIdMappingPolicy
    {
        private const int LegacyChapter = 2;
        private const int LegacyChapterMaximumStage = 20;
        private const int FirstMappedGlobalStage = 21;
        private const int FirstMappedChapter = 3;
        private const int StagesPerMappedChapter = 10;

        public static string ToContentStageId(int globalStage)
        {
            if (globalStage < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(globalStage));
            }

            if (globalStage <= LegacyChapterMaximumStage)
            {
                return $"{LegacyChapter}-{globalStage}";
            }

            int offset = globalStage - FirstMappedGlobalStage;
            int chapter =
                FirstMappedChapter +
                offset / StagesPerMappedChapter;
            int localStage =
                1 + offset % StagesPerMappedChapter;
            return $"{chapter}-{localStage}";
        }

        public static bool TryToGlobalStage(
            string contentStageId,
            out int globalStage)
        {
            globalStage = 0;
            if (string.IsNullOrWhiteSpace(contentStageId))
            {
                return false;
            }

            string[] parts = contentStageId.Split('-');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], out int chapter) ||
                !int.TryParse(parts[1], out int localStage) ||
                localStage < 1)
            {
                return false;
            }

            if (chapter == LegacyChapter)
            {
                globalStage = localStage;
                return true;
            }

            if (chapter < FirstMappedChapter ||
                localStage > StagesPerMappedChapter)
            {
                return false;
            }

            globalStage = checked(
                FirstMappedGlobalStage +
                (chapter - FirstMappedChapter) *
                StagesPerMappedChapter +
                localStage - 1);
            return true;
        }
    }
}
