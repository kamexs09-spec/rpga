using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildMiren
{
    [MenuItem("Miren/Build Windows")]
    public static void Windows() {
        PlayerSettings.companyName = "Miren";
        PlayerSettings.productName = "잔향의 연대기";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        var result = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Miren.unity" },
            "Build/Windows/Miren.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        if(result.summary.result != BuildResult.Succeeded)
            throw new Exception("Windows build failed: " + result.summary.result);
    }
}
