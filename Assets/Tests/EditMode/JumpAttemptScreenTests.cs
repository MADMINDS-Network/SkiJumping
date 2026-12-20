using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SkiJumping.Tests
{
    public sealed class JumpAttemptScreenTests
    {
        [Test]
        public void AutomaticAttemptShowsEachStageAndTheResultThenRetryRestoresTheGate()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Hill.unity");
            try
            {
                var game = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<JumpGame>()).Single();
                var camera = game.Initialise();
                var attempt = new JumpAttempt();

                // Drive the same whole attempt as the physics checks and read the active labels in the hill scene.
                string[] ScreenAt(double time, bool tap = false)
                {
                    game.Present(attempt.Advance(time, tap));
                    Canvas.ForceUpdateCanvases();
                    return game.GetComponentsInChildren<Text>()
                        .Where(label => label.isActiveAndEnabled && label.canvas.isActiveAndEnabled)
                        .Select(label => label.text).ToArray();
                }

                var gate = ScreenAt(0);
                Assert.That(gate, Does.Contain("START"));
                Assert.That(camera.transform.forward.z, Is.LessThan(0));
                Assert.That(ScreenAt(1, tap: true), Does.Contain("INRUN"));
                Assert.That(camera.transform.forward.z, Is.GreaterThan(0));
                Assert.That(ScreenAt(9), Does.Contain("FLIGHT"));
                Assert.That(camera.transform.forward.z, Is.GreaterThan(0));

                // Current automatic playtest tune, independent of the scoring rules at K and H.
                Assert.That(ScreenAt(13), Is.EquivalentTo(new[] { "LANDING", "140.0 m" }));
                Assert.That(ScreenAt(15), Is.EquivalentTo(new[] {
                    "DISTANCE", "140.0 m", "96.0  DISTANCE POINTS", "RETRY"
                }));
                Assert.That(ScreenAt(16, tap: true), Is.EquivalentTo(gate));
                Assert.That(camera.transform.forward.z, Is.LessThan(0));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
