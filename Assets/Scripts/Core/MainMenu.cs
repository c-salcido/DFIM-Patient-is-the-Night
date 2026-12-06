using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Main buttons")]
    public CanvasGroup menuButtons;      // the parent object holding Continue / New Game / Credits / Quit
    public GameObject continueButton;
    public GameObject newGameButton;
    public GameObject creditsButton;

    [Header("Credits")]
    public GameObject creditsPanel;
    public GameObject creditsBackButton;

    public int firstLevelIndex = 1;

    void Start()
    {
        // Returning from the pause menu shouldn't be able to leave time frozen
        Time.timeScale = 1f;

        bool hasSave = GameSave.HasSave;
        continueButton.SetActive(hasSave);
        creditsPanel.SetActive(false);

        // Highlight a button so the menu works with the keyboard, not only the mouse
        Select(hasSave ? continueButton : newGameButton);
    }

    void Update()
    {
        if (creditsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            CloseCredits();

        // Clicking empty space deselects everything; bring the highlight back when the arrow keys are used
        if (EventSystem.current.currentSelectedGameObject == null && Input.GetAxisRaw("Vertical") != 0f)
            Select(creditsPanel.activeSelf ? creditsBackButton : (continueButton.activeSelf ? continueButton : newGameButton));
    }

    public void NewGame()
    {
        GameSave.Delete();
        SceneManager.LoadScene(firstLevelIndex);
    }

    public void ContinueGame() => GameSave.Continue();

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
        // Stops the arrow keys from wandering onto the buttons hidden behind the panel
        menuButtons.interactable = false;
        Select(creditsBackButton);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        menuButtons.interactable = true;
        Select(creditsButton);
    }

    public void QuitGame()
    {
        // Application.Quit is ignored in the editor, so stop Play mode instead
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Select(GameObject button)
    {
        // Clearing first makes sure the highlight actually refreshes
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
}