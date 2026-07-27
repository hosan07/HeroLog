using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEngine;

namespace HeroLog.EditorTools
{
    [InitializeOnLoad]
    public static class HeroLogAndroidBuild
    {
        private const string MenuRoot =
            "HERO LOG/Build/Android Release (Project Isolated)";
        private const string BuildAndRunMenu =
            "HERO LOG/Build/Android Build And Run (Project Isolated)";
        private const string DefaultApkRelativePath =
            "Builds/Android/HeroLog-release.apk";
        private const string DefaultAabRelativePath =
            "Builds/Android/HeroLog-release.aab";

        static HeroLogAndroidBuild()
        {
            BuildPlayerWindow.RegisterBuildPlayerHandler(
                HandleBuildPlayerWindow);
        }

        [MenuItem(MenuRoot)]
        public static void BuildReleaseFromMenu()
        {
            BuildAndroidWithScopedTools(
                CreateReleaseOptions(BuildOptions.None));
        }

        [MenuItem(BuildAndRunMenu)]
        public static void BuildAndRunFromMenu()
        {
            BuildAndroidWithScopedTools(
                CreateReleaseOptions(BuildOptions.AutoRunPlayer));
        }

        public static void BuildReleaseFromCommandLine()
        {
            BuildReleaseFromMenu();
        }

        public static string DescribeEnvironmentForAutomation()
        {
            AndroidBuildEnvironment environment =
                ResolveEnvironment();
            return
                $"Gradle {environment.GradleVersion} | " +
                $"Gradle root {environment.GradleRoot} | " +
                $"JDK {environment.JdkRoot} | " +
                $"SDK {environment.SdkRoot} | " +
                $"NDK {environment.NdkRoot}";
        }

        public static string VerifyScopedGradleRestoreForAutomation()
        {
            string before = AndroidExternalToolsSettings.Gradle.path;
            string during = string.Empty;
            RunWithScopedGradle(
                ResolveEnvironment(),
                () => during =
                    AndroidExternalToolsSettings.Gradle.path);
            string after = AndroidExternalToolsSettings.Gradle.path;
            if (!string.Equals(
                    before,
                    after,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Hero Log 빌드 후 전역 Gradle 경로 복원에 실패했습니다.");
            }

            return
                $"before={before} | during={during} | after={after}";
        }

        private static void HandleBuildPlayerWindow(
            BuildPlayerOptions options)
        {
            if (options.target != BuildTarget.Android)
            {
                BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
                return;
            }

            BuildAndroidWithScopedTools(options);
        }

        private static BuildPlayerOptions CreateReleaseOptions(
            BuildOptions buildOptions)
        {
            string outputPath = Path.Combine(
                ProjectRoot,
                EditorUserBuildSettings.buildAppBundle
                    ? DefaultAabRelativePath
                    : DefaultApkRelativePath);
            return new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = buildOptions
            };
        }

        private static void BuildAndroidWithScopedTools(
            BuildPlayerOptions options)
        {
            if (options.scenes == null || options.scenes.Length == 0)
            {
                throw new InvalidOperationException(
                    "Android 빌드에 포함할 Scene이 없습니다.");
            }

            string outputDirectory =
                Path.GetDirectoryName(options.locationPathName);
            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            AndroidBuildEnvironment environment =
                ResolveEnvironment();
            RunWithScopedGradle(
                environment,
                () =>
                {
                    Debug.Log(
                        "HERO LOG Android build started.\n" +
                        $"Temporary Gradle: {environment.GradleRoot}\n" +
                        $"Build And Run: " +
                        $"{(options.options & BuildOptions.AutoRunPlayer) != 0}");
                    BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
                });
            Debug.Log(
                "HERO LOG Android build finished.\n" +
                $"Output: {options.locationPathName}\n" +
                $"Restored Gradle: " +
                $"{AndroidExternalToolsSettings.Gradle.path}");
        }

        private static void RunWithScopedGradle(
            AndroidBuildEnvironment environment,
            Action action)
        {
            string previousGradlePath =
                AndroidExternalToolsSettings.Gradle.path;
            try
            {
                AndroidExternalToolsSettings.Gradle.path =
                    environment.GradleRoot;
                action();
            }
            finally
            {
                AndroidExternalToolsSettings.Gradle.path =
                    previousGradlePath;
            }
        }

        private static AndroidBuildEnvironment ResolveEnvironment()
        {
            string editorRoot = Path.GetFullPath(
                Path.Combine(
                    EditorApplication.applicationContentsPath,
                    "..",
                    ".."));
            string androidPlayerRoot = Path.Combine(
                editorRoot,
                "PlaybackEngines",
                "AndroidPlayer");
            string gradleRoot = Path.Combine(
                androidPlayerRoot,
                "Tools",
                "gradle");
            string gradleLib = Path.Combine(gradleRoot, "lib");
            string launcherJar = Directory.Exists(gradleLib)
                ? Directory.GetFiles(
                        gradleLib,
                        "gradle-launcher-*.jar")
                    .OrderByDescending(path => path)
                    .FirstOrDefault()
                : null;
            if (string.IsNullOrWhiteSpace(launcherJar))
            {
                throw new InvalidOperationException(
                    "현재 Unity 버전의 내장 Gradle을 찾을 수 없습니다.");
            }

            string version = Path.GetFileNameWithoutExtension(launcherJar)
                .Substring("gradle-launcher-".Length);
            if (!TryParseVersion(version, out Version parsed) ||
                parsed < new Version(9, 1))
            {
                throw new InvalidOperationException(
                    $"Gradle 9.1 이상이 필요하지만 {version}이 발견됐습니다.");
            }

            string jdkRoot = Path.Combine(androidPlayerRoot, "OpenJDK");
            string sdkRoot = Path.Combine(androidPlayerRoot, "SDK");
            string ndkRoot = Path.Combine(androidPlayerRoot, "NDK");
            ValidateDirectory(gradleRoot, "Unity 내장 Gradle");
            ValidateDirectory(jdkRoot, "Unity 내장 JDK");
            ValidateDirectory(sdkRoot, "Unity 내장 Android SDK");
            ValidateDirectory(ndkRoot, "Unity 내장 Android NDK");
            return new AndroidBuildEnvironment(
                version,
                gradleRoot,
                jdkRoot,
                sdkRoot,
                ndkRoot);
        }

        private static bool TryParseVersion(
            string value,
            out Version version)
        {
            string numeric = new string(
                value.TakeWhile(
                    character =>
                        char.IsDigit(character) ||
                        character == '.')
                    .ToArray());
            return Version.TryParse(numeric, out version);
        }

        private static void ValidateDirectory(
            string path,
            string label)
        {
            if (!Directory.Exists(path))
            {
                throw new DirectoryNotFoundException(
                    $"{label} 경로가 없습니다: {path}");
            }
        }

        private static string ProjectRoot =>
            Path.GetDirectoryName(Application.dataPath);

        private readonly struct AndroidBuildEnvironment
        {
            public AndroidBuildEnvironment(
                string gradleVersion,
                string gradleRoot,
                string jdkRoot,
                string sdkRoot,
                string ndkRoot)
            {
                GradleVersion = gradleVersion;
                GradleRoot = gradleRoot;
                JdkRoot = jdkRoot;
                SdkRoot = sdkRoot;
                NdkRoot = ndkRoot;
            }

            public string GradleVersion { get; }

            public string GradleRoot { get; }

            public string JdkRoot { get; }

            public string SdkRoot { get; }

            public string NdkRoot { get; }
        }
    }
}
