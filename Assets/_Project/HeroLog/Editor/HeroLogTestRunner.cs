using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

namespace HeroLog.EditorTools
{
    public static class HeroLogTestRunner
    {
        private const string EditModeAssemblyName = "HeroLog.EditModeTests";

        [MenuItem("HERO LOG/Tests/Run EditMode Tests")]
        public static void RunFromMenu()
        {
            TestSummary summary = RunEditModeTests();
            string message = FormatSummary(summary);
            WriteResult(message);

            if (summary.Failed > 0)
            {
                Debug.LogError(message);
                return;
            }

            Debug.Log(message);
        }

        public static string RunForAutomation()
        {
            TestSummary summary = RunEditModeTests();
            string message = FormatSummary(summary);
            WriteResult(message);

            if (summary.Failed > 0)
            {
                throw new InvalidOperationException(
                    $"{message}\n{summary.FailureDetails}");
            }

            return message;
        }

        private static string FormatSummary(TestSummary summary)
        {
            return
                $"HERO LOG EditMode tests: passed={summary.Passed}, " +
                $"failed={summary.Failed}, skipped={summary.Skipped}";
        }

        private static void WriteResult(string message)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string tempDirectory = Path.Combine(projectRoot, "Temp");
            Directory.CreateDirectory(tempDirectory);
            File.WriteAllText(
                Path.Combine(tempDirectory, "HeroLogEditModeTestResult.txt"),
                message);
        }

        private static TestSummary RunEditModeTests()
        {
            TestRunnerApi api = ScriptableObject.CreateInstance<TestRunnerApi>();
            SummaryCallbacks callbacks = new SummaryCallbacks();
            api.RegisterCallbacks(callbacks);

            Filter filter = new Filter
            {
                testMode = TestMode.EditMode,
                assemblyNames = new[] { EditModeAssemblyName }
            };
            ExecutionSettings settings = new ExecutionSettings(filter)
            {
                runSynchronously = true
            };

            api.Execute(settings);
            api.UnregisterCallbacks(callbacks);
            UnityEngine.Object.DestroyImmediate(api);
            return callbacks.Summary;
        }

        private sealed class SummaryCallbacks : ICallbacks
        {
            private readonly List<string> failures =
                new List<string>();

            public TestSummary Summary { get; private set; }

            public void RunStarted(ITestAdaptor testsToRun)
            {
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                Summary = new TestSummary(
                    result.PassCount,
                    result.FailCount,
                    result.SkipCount,
                    string.Join("\n", failures));
            }

            public void TestStarted(ITestAdaptor test)
            {
            }

            public void TestFinished(ITestResultAdaptor result)
            {
                if (result.TestStatus == TestStatus.Failed &&
                    !result.HasChildren)
                {
                    failures.Add(
                        $"{result.FullName}: {result.Message}");
                }
            }
        }

        private readonly struct TestSummary
        {
            public TestSummary(
                int passed,
                int failed,
                int skipped,
                string failureDetails)
            {
                Passed = passed;
                Failed = failed;
                Skipped = skipped;
                FailureDetails = failureDetails ?? string.Empty;
            }

            public int Passed { get; }

            public int Failed { get; }

            public int Skipped { get; }

            public string FailureDetails { get; }
        }
    }
}
