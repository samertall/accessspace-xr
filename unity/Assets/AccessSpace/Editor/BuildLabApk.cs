using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AccessSpace {
public static class BuildLabApk {
    [MenuItem("AccessSpace/Build test APK")]
    public static void Build() {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Stop Play Mode and finish compilation first.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Switch to the official PICO template Android build profile first.");
        var packages = PackageInfo.GetAllRegisteredPackages();
        if (!packages.Any(p => p.name == "com.bytedance.pico.xr" || p.name == "com.bytedance.pico.spatialadapter"))
            throw new InvalidOperationException("Install the official PICO OS 6 SDK using the program setup guide. Legacy PICO SDK is not supported.");
        var scene = SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path) || scene.isDirty)
            throw new InvalidOperationException("Save the configured XR scene before building.");
        var lab = UnityEngine.Object.FindFirstObjectByType<AccessSpaceLab>();
        if (lab == null || lab.gameObject.scene != scene || !lab.isActiveAndEnabled)
            throw new InvalidOperationException("Install and enable AccessSpaceLab in the active scene.");
        if (lab.viewCamera == null && Camera.main == null)
            throw new InvalidOperationException("Assign the active PICO XR camera.");
        if (!EditorUtility.DisplayDialog("Build AccessSpace test APK",
            "Confirm that the official OS 6 XR template smoke test has passed, the emulator ABI and Android settings are correct, and this scene is ready for native testing. This builds a test APK; it does not verify native compatibility.", "Build", "Cancel")) return;
        var path = EditorUtility.SaveFilePanel("Save test APK", "", "AccessSpace-XR-test", "apk");
        if (string.IsNullOrEmpty(path)) return;
        if (!path.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose an APK file.");
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        try {
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { scene.path },
                target = BuildTarget.Android,
                locationPathName = path,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded || !File.Exists(path))
                throw new InvalidOperationException("Android build failed: " + report.summary.result);
            using (var stream = File.OpenRead(path))
            using (var sha = System.Security.Cryptography.SHA256.Create()) {
                Debug.Log("AccessSpace test APK: " + path + "\nSHA-256: " +
                    BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant() +
                    "\nNative emulator verification still required.");
            }
        } finally {
            EditorUserBuildSettings.buildAppBundle = previousBundle;
        }
    }
}
}
