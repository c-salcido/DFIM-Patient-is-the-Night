using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseScreen : MonoBehaviour
{
    public GameObject container;

    // Read by the PlayerController so it ignores input while the game is paused
    public static bool IsPaused { get; private set; }

    void Start()
    {
        // Make sure each scene starts unpaused, even if we left the last one mid-pause
        Resume();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            // Same key opens and closes the menu
            if (IsPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        container.SetActive(true);
        // Stops physics, Time.deltaTime-based movement, animators and WaitForSeconds
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        IsPaused = false;
        container.SetActive(false);
        Time.timeScale = 1f;
    }

    // timeScale persists across scenes, so Resume() resets it before loading the menu
    public void ReturnToMenu(int sceneIndex)
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            GameSave.Save(player);

        Resume();
        // The player and the camera rig are both DontDestroyOnLoad; without this they follow us into the menu
        // (player falls forever, two audio listeners) and block the level's own copies when we continue
        DontDestroy.DestroyAll();
        SceneManager.LoadScene(sceneIndex);
    }

    // Also save if the game is closed from the pause menu's Quit button or the window
    void OnApplicationQuit()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) GameSave.Save(player);
    }
}