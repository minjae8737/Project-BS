using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader
{
    public async UniTask LoadScene(string sceneName)
    {
        AsyncOperation operation =  SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            Debug.LogWarning($"[SceneLoader] {sceneName} 은 존재하지 않는 씬입니다.");
        }
        else
        {
            await operation;
        }
    }
}