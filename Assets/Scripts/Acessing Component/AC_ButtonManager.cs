using UnityEngine;
using UnityEngine.SceneManagement;

public class AC_ButtonManager : MonoBehaviour
{
    public void OnPauseButton()
    {
        Time.timeScale = 0f;
    }

    public void OnResumeButton()
    {
        Time.timeScale = 1f;
    }

    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}