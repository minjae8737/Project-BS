using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private InputController inputController;
    private int pauseCount = 0;

    private void Start()
    {
        //FIXME 씬 추가되면 변경
        inputController.OnPlayerMode();

        StageManager.Instance.Init();
    }

    public void RequestPause()
    {
        if (pauseCount == 0)
        {
            Time.timeScale = 0;
            inputController.OnUIMode();
        }

        pauseCount++;
    }

    public void RequestResume()
    {
        pauseCount--;

        if (pauseCount < 0)
        {
            pauseCount = 0;
            Debug.LogError("[GameManager] 중복된 Resume 요청이 있습니다.", this);
        }
        else if (pauseCount == 0)
        {
            Time.timeScale = 1;
            inputController.OnPlayerMode();
        }
    }
}