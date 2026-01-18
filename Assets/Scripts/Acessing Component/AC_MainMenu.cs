using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject MainMenu; // drag canvas menu kamu ke sini di inspector

    void Start()
    {
        // Saat game mulai, waktu dihentikan dulu (belum play)
        Time.timeScale = 0f;
        MainMenu.SetActive(true);
    }

    public void StartGame()
    {
        // Sembunyikan menu dan mulai game
        MainMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        // Keluar dari game (berfungsi di build)
        Application.Quit();
        Debug.Log("Quit game"); // ini cuma muncul di editor
    }
}
