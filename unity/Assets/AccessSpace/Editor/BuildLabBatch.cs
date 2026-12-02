using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AccessSpace {
public static class BuildLabBatch {
    // Build only an already configured and saved scene. Never silently install or configure XR.
    public static void Build() {
        if (!Application.isBatchMode) throw new InvalidOperationException("Run this command in batch mode.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Launch Unity with -buildTarget Android.");
        if (!PackageInfo.GetAllRegisteredPackages().Any(p => p.name == "com.bytedance.pico.xr"))
            throw new InvalidOperationException("Official OS 6 XR package not installed.");
        var scenePath = Environment.GetEnvironmentVariable("ACCESSSPACE_SCENE");
        var apkPath = Environment.GetEnvironmentVariable("ACCESSSPACE_APK");
        if (string.IsNullOrWhiteSpace(scenePath) || !scenePath.StartsWith("Assets/", StringComparison.Ordinal) ||
            !scenePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) || !File.Exists(scenePath))
            throw new InvalidOperationException("Set ACCESSSPACE_SCENE to the saved configured XR scene.");
        if (string.IsNullOrWhiteSpace(apkPath) || !Path.IsPathRooted(apkPath) ||
            !apkPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) || File.Exists(apkPath))
            throw new InvalidOperationException("Set ACCESSSPACE_APK to a new absolute APK output path.");
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var lab = UnityEngine.Object.FindFirstObjectByType<AccessSpaceLab>();
        if (lab == null || lab.gameObject.scene != scene || !lab.isActiveAndEnabled ||
            (lab.viewCamera == null && Camera.main == null))
            throw new InvalidOperationException("Scene must have an enabled lab and assigned active XR camera.");
        Directory.CreateDirectory(Path.GetDirectoryName(apkPath));
        var previous = EditorUserBuildSettings.buildAppBundle;
        try {
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { scenePath }, target = BuildTarget.Android,
                locationPathName = apkPath, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded || !File.Exists(apkPath))
                throw new InvalidOperationException("APK build failed: " + report.summary.result);
            using (var stream = File.OpenRead(apkPath))
            using (var sha = System.Security.Cryptography.SHA256.Create()) {
                var digest = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
                File.WriteAllText(apkPath + ".sha256", digest + "  " + Path.GetFileName(apkPath) + Environment.NewLine);
                Debug.Log("AccessSpace TEST APK built. Native verification still required. SHA-256: " + digest);
            }
        } finally { EditorUserBuildSettings.buildAppBundle = previous; }
    }
}
}
