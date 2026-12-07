using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ChromeheartReleaseBuild
{
    [MenuItem("Chromeheart/Build signed Android AAB and APK")]
    public static void Build()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new BuildFailedException("Install Android Build Support, SDK, NDK and OpenJDK for this Unity editor.");

        var originalSigning = ReadSigning();
        var suppliedKeystore = Environment.GetEnvironmentVariable("CHROMEHEART_KEYSTORE");
        var signing = string.IsNullOrEmpty(suppliedKeystore) ? originalSigning : (
            custom: true,
            path: suppliedKeystore,
            alias: Environment.GetEnvironmentVariable("CHROMEHEART_KEY_ALIAS"),
            storePassword: Environment.GetEnvironmentVariable("CHROMEHEART_KEYSTORE_PASSWORD"),
            keyPassword: Environment.GetEnvironmentVariable("CHROMEHEART_KEY_PASSWORD"));

        if (!signing.custom || string.IsNullOrEmpty(signing.path) || string.IsNullOrEmpty(signing.alias) ||
            string.IsNullOrEmpty(signing.storePassword) || string.IsNullOrEmpty(signing.keyPassword))
            throw new BuildFailedException("Select an external keystore and enter its passwords in Unity Publishing Settings.");

        string projectRoot = Path.GetFullPath(".") + Path.DirectorySeparatorChar;
        string keyPath = Path.GetFullPath(signing.path);
        if (!File.Exists(keyPath) || keyPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
            throw new BuildFailedException("The release keystore must be an existing file outside this repository.");

        var originalProductName = PlayerSettings.productName;
        var originalBundleMode = EditorUserBuildSettings.buildAppBundle;
        try
        {
            ApplySigning(signing);
            PlayerSettings.productName = "Chromeheart";
            Directory.CreateDirectory("Builds/Android");
            BuildFile("Builds/Android/Chromeheart.aab", true);
            BuildFile("Builds/Android/Chromeheart.apk", false);
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = originalBundleMode;
            PlayerSettings.productName = originalProductName;
            ApplySigning(originalSigning);
        }
    }

    private static (bool custom, string path, string alias, string storePassword, string keyPassword) ReadSigning()
    {
        return (PlayerSettings.Android.useCustomKeystore, PlayerSettings.Android.keystoreName,
            PlayerSettings.Android.keyaliasName, PlayerSettings.Android.keystorePass,
            PlayerSettings.Android.keyaliasPass);
    }

    private static void ApplySigning((bool custom, string path, string alias, string storePassword, string keyPassword) signing)
    {
        PlayerSettings.Android.useCustomKeystore = signing.custom;
        PlayerSettings.Android.keystoreName = signing.path;
        PlayerSettings.Android.keyaliasName = signing.alias;
        PlayerSettings.Android.keystorePass = signing.storePassword;
        PlayerSettings.Android.keyaliasPass = signing.keyPassword;
    }

    private static void BuildFile(string destination, bool bundle)
    {
        EditorUserBuildSettings.buildAppBundle = bundle;
        var build = BuildPlayerOptionsFor(destination);
        var report = BuildPipeline.BuildPlayer(build);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"{destination}: {report.summary.result}");
        Debug.Log($"Signed Android build written to {destination}");
    }

    private static BuildPlayerOptions BuildPlayerOptionsFor(string destination)
    {
        return new BuildPlayerOptions
        {
            scenes = Array.ConvertAll(
                Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled),
                scene => scene.path),
            locationPathName = destination,
            target = BuildTarget.Android,
            options = BuildOptions.StrictMode
        };
    }

}
