using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AccessSpace {
    // Applied to the build scene, not to the user's original XR template on disk.
    public sealed class CloudSceneIntegration : IProcessSceneWithReport, IPreprocessBuildWithReport {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report) {
            if (report == null || report.summary.platform != BuildTarget.Android) return;
#if UNITY_CLOUD_BUILD
            const string expected = "efae9a630179730a8b3bd52aaa3e569f7b19a23d";
            const string marker = "ProjectSettings/AccessSpaceTemplateRevision.txt";
            if (UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages().Any(p => p.name == "com.bytedance.pico.spatialadapter"))
                throw new BuildFailedException("AccessSpace: unused SpatialAdapter must not be installed for the Unity 6000.6 XR player build.");
            if (!File.Exists(marker) || File.ReadAllText(marker).Trim() != expected)
                throw new BuildFailedException("AccessSpace: official template pre-build hook did not finish.");
            if (!File.Exists("Assets/Scenes/SampleScene.unity") ||
                !EditorBuildSettings.scenes.Any(x => x.enabled && x.path == "Assets/Scenes/SampleScene.unity"))
                throw new BuildFailedException("AccessSpace: required PICO XR sample scene is missing or disabled.");
#endif
        }
        public void OnProcessScene(Scene scene, BuildReport report) {
            if (report == null || report.summary.platform != BuildTarget.Android) return;
            if (scene.path != "Assets/Scenes/SampleScene.unity") return;
            if (!UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages().Any(p => p.name == "com.bytedance.pico.xr"))
                throw new BuildFailedException("Official PICO OS 6 XR package is required.");
            var roots = scene.GetRootGameObjects();
            var cameras = roots.SelectMany(root => root.GetComponentsInChildren<Camera>(true))
                .Where(camera => camera.CompareTag("MainCamera") && camera.isActiveAndEnabled).ToArray();
            if (cameras.Length != 1) throw new BuildFailedException("Expected one active main XR camera in official PICO sample scene.");
            var existing = roots.SelectMany(root => root.GetComponentsInChildren<AccessSpaceLab>(true)).ToArray();
            if (existing.Length > 1) throw new BuildFailedException("Multiple lab instances found.");
            AccessSpaceLab lab;
            if (existing.Length == 0) {
                var root = new GameObject("AccessSpace Lab");
                SceneManager.MoveGameObjectToScene(root, scene);
                lab = root.AddComponent<AccessSpaceLab>();
            } else lab = existing[0];
            if (!lab.isActiveAndEnabled) throw new BuildFailedException("AccessSpace lab is inactive.");
            lab.viewCamera = cameras[0];
            Debug.Log("AccessSpace: integrated lab into the official PICO XR Android build scene.");
        }
    }
}
