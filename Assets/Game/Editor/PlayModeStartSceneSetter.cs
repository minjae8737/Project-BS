using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class PlayModeStartSceneSetter
{
    static PlayModeStartSceneSetter()
    {
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Game/Scenes/BootScene.unity");
        
        if (sceneAsset == null)
        {
            Debug.LogError("[PlayModeStartSceneSetter] 부트 씬을 찾지 못함. [Assets/Game/Scenes/BootScene.unity]");
            return;
        }

        EditorSceneManager.playModeStartScene = sceneAsset;
    }
}
