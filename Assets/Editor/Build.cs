using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SkiJumping.Editor
{
    public static class Build
    {
        const string Scene = "Assets/Scenes/Hill.unity";

        public static void Android()
        {
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Scene },
                locationPathName = "Builds/SkiJumping.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build {report.summary.result} with {report.summary.totalErrors} errors.");
            var apk = new FileInfo(report.summary.outputPath);
            Debug.Log($"Built {apk.FullName} ({apk.Length} bytes)");
        }

        public static void Capture()
        {
            Directory.CreateDirectory("Builds/Frames");
            EditorSceneManager.OpenScene(Scene);
            ShaderUtil.allowAsyncCompilation = false;
            var game = Object.FindAnyObjectByType<JumpGame>();
            var camera = game.Initialise();
            var attempt = new JumpAttempt();
            var target = new RenderTexture(1600, 720, 24) { antiAliasing = 4 };
            camera.targetTexture = target;

            void Save(string name, double at, bool tap = false)
            {
                var frame = attempt.Advance(at, tap);
                game.Present(frame);
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                File.WriteAllBytes($"Builds/Frames/{name}.png", image.EncodeToPNG());
                Debug.Log($"Captured {name} {frame.Phase} {frame.Forward:F2}m");
                Object.DestroyImmediate(image);
                RenderTexture.active = null;
            }

            Save("Gate", 0);
            Save("Start", 1, true);
            Save("Inrun", 5.5);
            Save("Lip", 7.39);
            Save("Flight", 9.7);
            Save("LateFlight", 11.82);
            Save("Landing", 12.79);
            Save("Results", 15);
            Save("Retry", 16, true);

            camera.targetTexture = null;
            target.Release();
            Object.DestroyImmediate(target);
        }
    }
}
