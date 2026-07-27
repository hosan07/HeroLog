using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace HeroLog.EditorTools
{
    [InitializeOnLoad]
    public static class HeroLogAndroidBuild
    {
        private const string MenuRoot =
            "HERO LOG/Build/Android Release (Project Isolated)";
        private const string DefaultApkRelativePath =
            "Builds/Android/HeroLog-release.apk";
        private const string DefaultAabRelativePath =
            "Builds/Android/HeroLog-release.aab";
        private const string ExportRelativePath =
            "Library/HeroLogAndroidBuild/GradleProject";
        private const string GradleHomeRelativePath =
            "Library/HeroLogAndroidBuild/GradleUserHome";

        static HeroLogAndroidBuild()
        {
            BuildPlayerWindow.RegisterBuildPlayerHandler(
                HandleBuildPlayerWindow);
        }

        [MenuItem(MenuRoot)]
        public static void BuildReleaseFromMenu()
        {
            string projectRoot = ProjectRoot;
            string outputPath = Path.Combine(
                projectRoot,
                EditorUserBuildSettings.buildAppBundle
                    ? DefaultAabRelativePath
                    : DefaultApkRelativePath);
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };
            BuildAndroidIsolated(options);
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
                $"JDK {environment.JdkRoot} | " +
                $"SDK {environment.SdkRoot} | " +
                $"NDK {environment.NdkRoot} | " +
                $"project cache {environment.GradleUserHome}";
        }

        private static void HandleBuildPlayerWindow(
            BuildPlayerOptions options)
        {
            if (options.target != BuildTarget.Android)
            {
                BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
                return;
            }

            BuildAndroidIsolated(options);
        }

        private static void BuildAndroidIsolated(
            BuildPlayerOptions requestedOptions)
        {
            if (requestedOptions.scenes == null ||
                requestedOptions.scenes.Length == 0)
            {
                throw new InvalidOperationException(
                    "Android 빌드에 포함할 Scene이 없습니다.");
            }

            AndroidBuildEnvironment environment =
                ResolveEnvironment();
            bool development =
                (requestedOptions.options & BuildOptions.Development) != 0;
            bool appBundle = EditorUserBuildSettings.buildAppBundle;
            string task = appBundle
                ? development ? "bundleDebug" : "bundleRelease"
                : development ? "assembleDebug" : "assembleRelease";
            string requestedOutput = ResolveRequestedOutputPath(
                requestedOptions.locationPathName,
                appBundle);
            string exportPath = Path.Combine(
                ProjectRoot,
                ExportRelativePath);

            Directory.CreateDirectory(exportPath);
            Directory.CreateDirectory(environment.GradleUserHome);
            Directory.CreateDirectory(
                Path.GetDirectoryName(requestedOutput));

            BuildPlayerOptions exportOptions = requestedOptions;
            exportOptions.locationPathName = exportPath;
            exportOptions.options |=
                BuildOptions.AcceptExternalModificationsToPlayer;
            exportOptions.options &= ~BuildOptions.AutoRunPlayer;

            try
            {
                EditorUtility.DisplayProgressBar(
                    "HERO LOG Android Build",
                    "Unity Android 프로젝트를 생성하는 중...",
                    0.15f);
                BuildReport report = BuildPipeline.BuildPlayer(exportOptions);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Unity Android 프로젝트 생성에 실패했습니다. " +
                        $"결과: {report.summary.result}");
                }

                EditorUtility.DisplayProgressBar(
                    "HERO LOG Android Build",
                    $"프로젝트 전용 Gradle {environment.GradleVersion} " +
                    "빌드 중...",
                    0.7f);
                RunGradle(environment, exportPath, task);

                string generatedOutput = FindGeneratedOutput(
                    exportPath,
                    appBundle,
                    development);
                File.Copy(
                    generatedOutput,
                    requestedOutput,
                    overwrite: true);
                Debug.Log(
                    "HERO LOG Android build succeeded.\n" +
                    $"Gradle: {environment.GradleVersion}\n" +
                    $"Project cache: {environment.GradleUserHome}\n" +
                    $"Output: {requestedOutput}\n" +
                    "Global Unity Gradle/JDK preferences were not changed.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void RunGradle(
            AndroidBuildEnvironment environment,
            string workingDirectory,
            string task)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = Path.Combine(
                    environment.JdkRoot,
                    "bin",
                    "java"),
                Arguments =
                    $"-classpath {Quote(environment.GradleLauncherJar)} " +
                    "org.gradle.launcher.GradleMain --no-daemon " +
                    "\"-Dorg.gradle.jvmargs=-Xmx3876m\" " +
                    task,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            startInfo.EnvironmentVariables["JAVA_HOME"] =
                environment.JdkRoot;
            startInfo.EnvironmentVariables["ANDROID_HOME"] =
                environment.SdkRoot;
            startInfo.EnvironmentVariables["ANDROID_SDK_ROOT"] =
                environment.SdkRoot;
            startInfo.EnvironmentVariables["ANDROID_NDK_ROOT"] =
                environment.NdkRoot;
            startInfo.EnvironmentVariables["GRADLE_USER_HOME"] =
                environment.GradleUserHome;

            StringBuilder output = new StringBuilder();
            using (Process process = new Process { StartInfo = startInfo })
            {
                process.OutputDataReceived += (_, eventArgs) =>
                {
                    if (eventArgs.Data != null)
                    {
                        output.AppendLine(eventArgs.Data);
                    }
                };
                process.ErrorDataReceived += (_, eventArgs) =>
                {
                    if (eventArgs.Data != null)
                    {
                        output.AppendLine(eventArgs.Data);
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();
                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException(
                        "Hero Log 전용 Gradle 빌드가 실패했습니다.\n" +
                        Tail(output.ToString(), 12000));
                }
            }

            Debug.Log(Tail(output.ToString(), 6000));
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
            string sdkRoot = Path.Combine(androidPlayerRoot, "SDK");
            string ndkRoot = Path.Combine(androidPlayerRoot, "NDK");
            string jdkRoot = Path.Combine(androidPlayerRoot, "OpenJDK");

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
                    "Unity 내장 Gradle launcher를 찾을 수 없습니다.");
            }

            string version = Path.GetFileNameWithoutExtension(launcherJar)
                .Substring("gradle-launcher-".Length);
            if (!TryParseVersion(version, out Version parsed) ||
                parsed < new Version(9, 1))
            {
                throw new InvalidOperationException(
                    $"Gradle 9.1 이상이 필요하지만 {version}이 발견됐습니다.");
            }

            ValidateDirectory(jdkRoot, "Unity 내장 JDK");
            ValidateDirectory(sdkRoot, "Unity 내장 Android SDK");
            ValidateDirectory(ndkRoot, "Unity 내장 Android NDK");
            return new AndroidBuildEnvironment(
                version,
                launcherJar,
                jdkRoot,
                sdkRoot,
                ndkRoot,
                Path.Combine(ProjectRoot, GradleHomeRelativePath));
        }

        private static string ResolveRequestedOutputPath(
            string requestedPath,
            bool appBundle)
        {
            string extension = appBundle ? ".aab" : ".apk";
            string fallback = Path.Combine(
                ProjectRoot,
                appBundle
                    ? DefaultAabRelativePath
                    : DefaultApkRelativePath);
            string path = string.IsNullOrWhiteSpace(requestedPath)
                ? fallback
                : requestedPath;
            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(ProjectRoot, path);
            }

            return string.Equals(
                    Path.GetExtension(path),
                    extension,
                    StringComparison.OrdinalIgnoreCase)
                ? path
                : Path.ChangeExtension(path, extension);
        }

        private static string FindGeneratedOutput(
            string exportPath,
            bool appBundle,
            bool development)
        {
            string variant = development ? "debug" : "release";
            string searchRoot = appBundle
                ? Path.Combine(
                    exportPath,
                    "launcher",
                    "build",
                    "outputs",
                    "bundle",
                    variant)
                : Path.Combine(
                    exportPath,
                    "launcher",
                    "build",
                    "outputs",
                    "apk",
                    variant);
            string extension = appBundle ? "*.aab" : "*.apk";
            string generated = Directory.Exists(searchRoot)
                ? Directory.GetFiles(
                        searchRoot,
                        extension,
                        SearchOption.AllDirectories)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault()
                : null;
            if (string.IsNullOrWhiteSpace(generated))
            {
                throw new FileNotFoundException(
                    $"Gradle 결과 파일을 찾을 수 없습니다: {searchRoot}");
            }

            return generated;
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

        private static string Quote(string value)
        {
            return $"\"{value.Replace("\"", "\\\"")}\"";
        }

        private static string Tail(string value, int maximumCharacters)
        {
            if (string.IsNullOrEmpty(value) ||
                value.Length <= maximumCharacters)
            {
                return value;
            }

            return value.Substring(value.Length - maximumCharacters);
        }

        private static string ProjectRoot =>
            Path.GetDirectoryName(Application.dataPath);

        private readonly struct AndroidBuildEnvironment
        {
            public AndroidBuildEnvironment(
                string gradleVersion,
                string gradleLauncherJar,
                string jdkRoot,
                string sdkRoot,
                string ndkRoot,
                string gradleUserHome)
            {
                GradleVersion = gradleVersion;
                GradleLauncherJar = gradleLauncherJar;
                JdkRoot = jdkRoot;
                SdkRoot = sdkRoot;
                NdkRoot = ndkRoot;
                GradleUserHome = gradleUserHome;
            }

            public string GradleVersion { get; }

            public string GradleLauncherJar { get; }

            public string JdkRoot { get; }

            public string SdkRoot { get; }

            public string NdkRoot { get; }

            public string GradleUserHome { get; }
        }
    }
}
