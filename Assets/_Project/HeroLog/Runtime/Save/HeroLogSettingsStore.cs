using System;
using System.IO;
using UnityEngine;

namespace HeroLog.Save
{
    public sealed class HeroLogSettingsStore
    {
        public const string SettingsFileName =
            "hero-log-device-settings-v001.json";

        private readonly string path;

        public HeroLogSettingsStore(string directoryPath)
        {
            path = Path.Combine(directoryPath, SettingsFileName);
        }

        public HeroLogSettingsData Load()
        {
            if (!File.Exists(path))
            {
                return new HeroLogSettingsData();
            }

            try
            {
                HeroLogSettingsData settings =
                    JsonUtility.FromJson<HeroLogSettingsData>(
                        File.ReadAllText(path));
                return settings ?? new HeroLogSettingsData();
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is ArgumentException)
            {
                return new HeroLogSettingsData();
            }
        }

        public bool Save(HeroLogSettingsData settings)
        {
            try
            {
                string directory = Path.GetDirectoryName(path);
                Directory.CreateDirectory(directory);
                string temporaryPath = path + ".pending";
                File.WriteAllText(
                    temporaryPath,
                    JsonUtility.ToJson(settings, prettyPrint: true));
                if (File.Exists(path))
                {
                    File.Replace(
                        temporaryPath,
                        path,
                        destinationBackupFileName: null);
                }
                else
                {
                    File.Move(temporaryPath, path);
                }

                return true;
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
