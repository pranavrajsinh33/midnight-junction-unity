using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class JunctionStartup
{
    const string Path = "Assets/Junction.unity";

    [InitializeOnLoadMethod]
    static void Schedule()
    {
        EditorApplication.delayCall += Configure;
    }

    static void Configure()
    {
        var game = AssetDatabase.LoadAssetAtPath<SceneAsset>(Path);
        if (!game) return;
        EditorSceneManager.playModeStartScene = game;

        // Handle a script refresh while the initial, untitled scene is already running.
        var active = SceneManager.GetActiveScene();
        if (EditorApplication.isPlaying && active.path == "" &&
            SceneManager.sceneCount == 1 && active.rootCount == 2 &&
            GameObject.Find("Main Camera") && GameObject.Find("Directional Light"))
        {
            EditorSceneManager.LoadSceneInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
        }
    }
}
